using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project.Battle
{
    internal readonly struct BoardPointer
    {
        const int MouseId = -1;
        public readonly int Id;
        public readonly Vector2 Position;
        public readonly bool Pressed, Released, Held, Canceled;

        static readonly List<RaycastResult> UiHits = new List<RaycastResult>();

        BoardPointer(int id, Vector2 position, bool pressed, bool released, bool held, bool canceled = false)
        {
            Id = id;
            Position = position;
            Pressed = pressed;
            Released = released;
            Held = held;
            Canceled = canceled;
        }

        public static bool TryRead(int activeId, out BoardPointer pointer)
        {
            pointer = default;
            var touch = Touchscreen.current?.primaryTouch;
            if (activeId != MouseId && touch != null)
            {
                var id = touch.touchId.ReadValue();
                var press = touch.press;
                if (activeId != 0 ? id == activeId : id != 0 && press.wasPressedThisFrame)
                {
                    pointer = new BoardPointer(id, touch.position.ReadValue(), press.wasPressedThisFrame,
                        press.wasReleasedThisFrame, press.isPressed,
                        touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled);
                    return true;
                }
            }
            if (activeId > 0 || Mouse.current == null) return false;
            var mouse = Mouse.current;
            var button = mouse.leftButton;
            pointer = new BoardPointer(MouseId, mouse.position.ReadValue(), button.wasPressedThisFrame,
                button.wasReleasedThisFrame, button.isPressed);
            return true;
        }

        public bool IsDragFrom(Vector2 start, float slop)
        {
            float pixels = Id == MouseId ? slop : slop * Mathf.Max(1f, Screen.height / 1080f);
            return (Position - start).sqrMagnitude > pixels * pixels;
        }

        public bool HitsUi()
        {
            var events = EventSystem.current;
            if (!events) return false;
            events.RaycastAll(new PointerEventData(events) { position = Position }, UiHits);
            bool hit = UiHits.Count > 0 && UiHits[0].module is GraphicRaycaster;
            UiHits.Clear();
            return hit;
        }
    }

    /// <summary>
    /// Kéo lính giữa các ô, lúc chuẩn bị.
    ///
    /// Kéo CẢ Ô chứ không kéo từng con. Lý do: một ô chỉ chứa lính cùng loại,
    /// nên nhóm trong ô là một đơn vị người chơi nghĩ tới — tách lẻ một con
    /// ra khỏi nhóm không có nghĩa gì trong luật của game này.
    ///
    /// Gắn lên GameObject có BattleBoard. Chỉ gắn cho lưới của PHE MÌNH —
    /// không gắn cho Grid_Enemy thì người chơi không xê dịch quân địch được,
    /// khỏi cần thêm luật kiểm tra.
    /// </summary>
    [RequireComponent(typeof(BattleBoard))]
    public sealed class UnitDragHandler : MonoBehaviour
    {
        [Tooltip("Lính đang kéo mờ đi bao nhiêu, để thấy ô bên dưới.")]
        [Range(0.2f, 1f)]
        [SerializeField] float dragAlpha = 0.6f;

        BattleBoard board;
        Camera cam;
        Gacha.RollService roll;
        int pointerId;
        Vector2 pressAt;

        readonly List<Unit> carried = new List<Unit>();
        int fromRow, fromCol;
        Vector3 grabOffset;
        Project.Visual.CellTiles cellTiles;
        bool draggingTiles;

        void Awake()
        {
            board = GetComponent<BattleBoard>();
            cellTiles = GetComponent<Project.Visual.CellTiles>();
            cam = Camera.main;
            roll = FindFirstObjectByType<Gacha.RollService>();
        }

        void Update()
        {
            if (Project.UI.BattleItemDrag.IsDragging || Project.UI.SharedSettings.IsPaused ||
                (roll && roll.IsPresenting) || !cam ||
                !BoardPointer.TryRead(pointerId, out var pointer) || pointer.Canceled)
            {
                CancelDrag();
                return;
            }

            if (pointerId == 0)
            {
                if (!pointer.Pressed || pointer.HitsUi() || !TryGrab(PointerWorld(pointer.Position))) return;
                pointerId = pointer.Id;
                pressAt = pointer.Position;
            }
            if (pointer.Released)
            {
                if (draggingTiles && !pointer.HitsUi()) Drop(PointerWorld(pointer.Position));
                else CancelDrag();
            }
            else if (!pointer.Held) CancelDrag();
            else if (draggingTiles || pointer.IsDragFrom(pressAt, 8f)) Carry(PointerWorld(pointer.Position));
        }

        Vector3 PointerWorld(Vector2 screen)
        {
            var p = cam.ScreenToWorldPoint(screen);
            p.z = 0f;
            return p;
        }

        // ── ba bước ───────────────────────────────────────────────────

        bool TryGrab(Vector3 world)
        {
            if (!board.Grid.WorldToCell(world, out var r, out var c)) return false;

            var list = board.UnitsAt(r, c);
            if (list.Count == 0) return false;

            carried.Clear();
            carried.AddRange(list);
            fromRow = r; fromCol = c;
            draggingTiles = false;

            // Nhớ lệch giữa con trỏ và tâm ô, để nhóm không nhảy giật vào
            // đúng con trỏ ngay khi bấm.
            grabOffset = board.Grid.CellToWorld(r, c) - world;

            return true;
        }

        void Carry(Vector3 world)
        {
            var centre = world + grabOffset;
            if (!draggingTiles)
            {
                foreach (var u in carried)
                    if (u != null && u.TryGetComponent<Project.Visual.PrepUnitRing>(out var ring)) ring.Dragging = true;
                SetAlpha(dragAlpha);
                cellTiles?.BeginDrag(carried[0].Definition, carried.Count, fromRow, fromCol);
                draggingTiles = true;
            }
            cellTiles?.HoverDrag(centre);
            for (var i = 0; i < carried.Count; i++)
            {
                if (carried[i] == null) continue;
                // Giữ nguyên đội hình trong lúc bay: lấy chỗ đứng ở ô (0,0)
                // rồi dời cả cụm theo con trỏ.
                var local = board.Grid.SlotToWorld(
                                0, 0, i, carried.Count, carried[i].Definition)
                          - board.Grid.CellToWorld(0, 0);
                carried[i].transform.position = centre + local;
            }
        }

        void Drop(Vector3 world)
        {
            var def = carried[0] != null ? carried[0].Definition : null;
            var ok = board.Grid.WorldToCell(world + grabOffset, out var r, out var c)
                  && (r != fromRow || c != fromCol)
                  && CanAcceptAll(r, c, def);

            if (!ok) { CancelDrag(); return; }

            // Rút hết khỏi ô cũ TRƯỚC khi đặt — nếu không thì con thứ hai
            // thấy ô đích đã có con thứ nhất và luật "cùng loại" tính nhầm.
            foreach (var u in carried) board.Remove(u);
            foreach (var u in carried) board.Place(u, r, c);
            cellTiles?.EndDrag(r, c);
            ClearDrag();
        }

        /// <summary>Ô đích nhận được HẾT cả nhóm, chứ không phải chỉ con đầu.</summary>
        bool CanAcceptAll(int row, int col, Data.UnitDefinition def)
        {
            if (!board.CanPlace(row, col, def)) return false;
            var capacity = def.Rank == Data.Rank.Mythic ? 1 : board.Grid.MaxPerCell;
            return board.CountAt(row, col) + carried.Count <= capacity;
        }

        void SetAlpha(float a)
        {
            foreach (var u in carried)
            {
                if (u == null) continue;
                foreach (var sr in u.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    var col = sr.color;
                    col.a = a;
                    sr.color = col;
                }
            }
        }

        void OnDisable() => CancelDrag();

        void CancelDrag()
        {
            if (draggingTiles)
            {
                var units = board.UnitsAt(fromRow, fromCol);
                for (int i = 0; i < units.Count; i++)
                    if (units[i])
                        units[i].transform.position = board.Grid.SlotToWorld(fromRow, fromCol, i, units.Count, units[i].Definition);
                cellTiles?.CancelDrag();
            }
            ClearDrag();
        }

        void ClearDrag()
        {
            if (draggingTiles)
            {
                SetAlpha(1f);
                foreach (var u in carried)
                    if (u != null && u.TryGetComponent<Project.Visual.PrepUnitRing>(out var ring)) ring.Dragging = false;
            }
            draggingTiles = false;
            pointerId = 0;
            carried.Clear();
        }
    }
}
