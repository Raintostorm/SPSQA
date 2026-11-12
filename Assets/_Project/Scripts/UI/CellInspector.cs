using Project.Battle;
using Project.Data;
using Project.Gacha;
using UnityEngine;

namespace Project.UI
{
    /// <summary>
    /// Bấm vào một ô có lính → mở bảng thông tin.
    ///
    /// Phân biệt BẤM với KÉO bằng quãng đường con trỏ đã đi.
    ///
    /// Chỉ sống ở màn chuẩn bị. Đang đánh mà mở bảng ra xem chỉ số thì vô
    /// nghĩa — và nút Bán, Tiến hoá lúc đó càng không được bấm.
    /// </summary>
    public sealed class CellInspector : MonoBehaviour
    {
        [SerializeField] BattleFlow flow;
        [SerializeField] BattleBoard allyBoard;
        [SerializeField] BattleBoard enemyBoard;
        [SerializeField] CellPanel panel;

        [Tooltip("Con trỏ xê dịch quá ngần này pixel thì tính là KÉO, không phải bấm.")]
        [SerializeField] float clickSlop = 8f;

        Camera cam;
        RollService roll;
        Vector2 pressAt;
        int pointerId;

        void Awake()
        {
            cam = Camera.main;
            roll = FindFirstObjectByType<RollService>();
        }

        void Update()
        {
            if ((flow && flow.Current != BattleFlow.Phase.Prep) || (roll && roll.IsPresenting) ||
                SharedSettings.IsPaused || BattleItemDrag.IsDragging || !cam ||
                !BoardPointer.TryRead(pointerId, out var pointer) || pointer.Canceled)
            {
                pointerId = 0;
                return;
            }

            if (pointerId == 0 && pointer.Pressed && !pointer.HitsUi())
            {
                pointerId = pointer.Id;
                pressAt = pointer.Position;
            }
            if (pointerId == 0) return;
            if (pointer.IsDragFrom(pressAt, clickSlop)) { pointerId = 0; return; }
            if (pointer.Released)
            {
                pointerId = 0;
                if (!pointer.HitsUi()) Inspect(ToWorld(pointer.Position));
            }
            else if (!pointer.Held) pointerId = 0;
        }

        void OnDisable() => pointerId = 0;

        Vector3 ToWorld(Vector2 screen)
        {
            var p = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, -cam.transform.position.z));
            p.z = 0f;
            return p;
        }

        void Inspect(Vector3 world)
        {
            if (Hit(allyBoard, world) || Hit(enemyBoard, world)) return;
            panel?.Close();          // bam ra cho trong thi dong bang
        }

        bool Hit(BattleBoard board, Vector3 world)
        {
            if (board == null) return false;
            if (!board.Grid.WorldToCell(world, out var row, out var col)) return false;
            if (board.CountAt(row, col) == 0) return false;
            panel?.Open(board, row, col);
            return true;
        }
    }
}
