const wheel = '../../../Assets/_Project/Resources/EventPreview/wheel.png';
const sets = [
    { id:'quest', title:'Quest', action:'Claim chest', reward:'+20 Gems', note:'Rương rung nhẹ rồi bật nắp, sao vàng bung lên.',
      buttons:[[26,39,480,175],[526,39,480,175],[1030,39,480,175]],
      closed:[246,310,451,349], open:[797,240,473,421], fx:[122,696,240,249] },
    { id:'lucky', title:'Lucky Reward', action:'Claim All', reward:'+500 Gold', note:'Hộp lá sen nảy lên rồi mở giữa gợn nước.',
      buttons:[[22,70,495,184],[520,70,495,184],[1017,70,495,184]],
      closed:[268,411,400,320], open:[805,286,430,445], fx:[132,789,570,190] },
    { id:'spin', title:'Spin!', action:'Spin · 50 Bone Coin', reward:'+100 pts', note:'Kim nảy theo vòng quay, chạm mốc thì hiện rương.',
      buttons:[[29,45,483,197],[527,45,483,197],[1025,45,483,197]],
      closed:[277,349,432,344], open:[800,267,447,428], fx:[1082,739,284,231], pointer:[150,713,222,278] }
];
let spriteId = 0;
function art(set, box, align='xMidYMax') {
    const [x,y,w,h] = box;
    const clip = 'crop-' + ++spriteId;
    return `<svg class="art" aria-hidden="true" viewBox="${box.join(' ')}" preserveAspectRatio="${align} meet"><defs><clipPath id="${clip}"><rect x="${x}" y="${y}" width="${w}" height="${h}"/></clipPath></defs><image clip-path="url(#${clip})" href="${set.id}-sheet.png" width="1536" height="1024"/></svg>`;
}
for (const set of sets) {
    const demo = document.createElement('section');
    demo.className = 'demo ' + set.id;
    demo.style.setProperty('--scene', `url('../events-review-v2/${set.id}-bg.png')`);
    demo.innerHTML = `<h2>${set.title}</h2><div class="stage">
        ${set.pointer ? `<img class="wheel" src="${wheel}" alt=""><div class="pointer">${art(set,set.pointer)}</div>` : ''}
        <div class="chest closed">${art(set,set.closed)}</div><div class="chest open">${art(set,set.open)}</div>
        <div class="fx">${art(set,set.fx,'xMidYMid')}</div><div class="loot" aria-hidden="true">${set.reward}</div>
        </div><div style="display:grid;justify-items:center;width:100%">
        <button class="action">${set.buttons.map(box => art(set,box,'xMidYMid')).join('')}<span>${set.action}</span></button>
        <small>${set.note}</small><span class="live" role="status" style="position:absolute;width:1px;height:1px;overflow:hidden;clip-path:inset(50%)"></span></div>`;
    const action = demo.querySelector('button');
    const live = demo.querySelector('.live');
    action.addEventListener('click', () => {
        demo.classList.add('play');
        action.disabled = true;
        live.textContent = set.reward;
        setTimeout(() => {
            demo.classList.remove('play');
            action.disabled = false;
        }, 2700);
    });
    document.querySelector('.grid').append(demo);
}
