const byId = id => document.getElementById(id);
const number = value => value.toLocaleString('en-US');
const reducedMotion = matchMedia('(prefers-reduced-motion: reduce)');
const icon = name => `<img src="${name}.png" alt="">`;
const play = (element, animation) => {
  element.classList.remove(animation);
  requestAnimationFrame(() => element.classList.add(animation));
};
for (const button of document.querySelectorAll('nav button')) {
  button.onclick = () => {
    for (const tab of document.querySelectorAll('nav button')) {
      byId(tab.dataset.screen).hidden = tab !== button;
      if (tab === button) tab.setAttribute('aria-current', 'page');
      else tab.removeAttribute('aria-current');
    }
  };
}
function showModal(title, body) {
  byId('modalTitle').textContent = title;
  byId('modalBody').innerHTML = body;
  byId('modal').showModal();
  byId('modal').scrollTop = 0;
}

const multipliers = [1, 2, 5, 10, 20];
const slices = [50, 100, 1000, 200, 500, 300];
let multiplierIndex = 0;
let bones = 1050;
let spinPoints = 0;
let spinning = false;
let angle = 0;
const wheel = byId('wheel');
const milestones = [
  [100, 'gold', '500 Gold'], [200, 'gem', '10 Gems'], [300, 'gold', '500 Gold'],
  [400, 'gem', '10 Gems'], [500, 'quest', '30 Recruit Tickets (ref.)'],
  [4500, 'gold', '2,500 Gold'], [5000, 'gem', '60 Gems'],
  [5000, 'gold', '2,500 Gold'], [5000, 'gem', '60 Gems'],
  [5000, 'stone', '15 Mythic Stones (ref.)'],
];
function renderSpin() {
  const multiplier = multipliers[multiplierIndex];
  const price = 50 * multiplier;
  byId('multi').textContent = `×${multiplier} Rewards`;
  byId('bones').textContent = number(bones);
  byId('less').disabled = spinning || multiplierIndex === 0;
  byId('more').disabled = spinning || multiplierIndex === multipliers.length - 1;
  byId('go').textContent = `Spin! · ${number(price)} Bone Coin`;
  byId('go').disabled = spinning || bones < price;
  const next = milestones.find(([points]) => points > spinPoints)?.[0] ?? 5000;
  byId('stageLabel').textContent = `Milestone · ${number(next)}`;
  byId('spinProgress').textContent = `${number(spinPoints)} pts`;
  byId('spinMeter').style.width = `${Math.min(100, 100 * spinPoints / next)}%`;
  wheel.innerHTML = slices.map((points, i) =>
    `<span style="--angle:${i * 60}deg">${number(points * multiplier)}</span>`).join('');
}
byId('less').onclick = () => { multiplierIndex--; renderSpin(); };
byId('more').onclick = () => { multiplierIndex++; renderSpin(); };
byId('wave').onclick = () => {
  bones += 2;
  renderSpin();
  play(byId('bones'), 'pop');
};
byId('go').onclick = async () => {
  const multiplier = multipliers[multiplierIndex];
  const price = 50 * multiplier;
  if (spinning || bones < price) return;
  spinning = true;
  bones -= price;
  renderSpin();
  byId('spinResult').textContent = 'Spinning…';
  const slice = Math.floor(Math.random() * slices.length);
  const landing = (360 - slice * 60) % 360;
  const end = angle + 1440 + ((landing - angle % 360 + 360) % 360);
  const motion = wheel.animate([{ transform: `rotate(${angle}deg)` }, { transform: `rotate(${end}deg)` }], {
    duration: reducedMotion.matches ? 1 : 2350, easing: 'cubic-bezier(.15,.73,.16,1)', fill: 'forwards'
  });
  await motion.finished;
  angle = landing;
  wheel.style.transform = `rotate(${angle}deg)`;
  motion.cancel();
  const earned = slices[slice] * multiplier;
  spinPoints += earned;
  spinning = false;
  renderSpin();
  byId('spinResult').textContent = `+${number(earned)} points`;
  play(byId('spinResult'), 'pop');
};
byId('spinGuide').onclick = () => showModal('Spin! Guide', `
  <p>Win a wave to earn <strong>2 Bone Coin</strong>. Spend Bone Coin to spin once and earn points toward milestones.</p>
  <p>The reward multiplier scales the cost and every slice value. At ×2, spend 100 Bone Coin and earn twice the points shown at ×1.</p>
`);
byId('preview').onclick = () => showModal('Reward Preview',
  milestones.map(([points, art, label], i) => `${i === 5 ? '<p class="missing">Intermediate rows are outside the supplied screenshots.</p>' : ''}
    <div class="prize"><strong>${number(points)} pts</strong><span>${icon(art)} ${label}</span></div>`).join('') +
  '<p class="missing">The reference shows four separate 5,000 labels. Their progression rule is pending.</p>');

const luckyMilestones = [[10, 'gold', '500 Gold'], [20, 'gem', '10 Gems'], [30, 'gold', '500 Gold']];
const rarities = [['Common',3],['Rare',9],['Epic',36],['Legendary',180]];
let clover = 0;
const claimedLucky = new Set();
function renderLucky() {
  byId('clovers').textContent = number(clover);
  byId('lilyTrack').innerHTML = luckyMilestones.map(([points, art, label]) => {
    const state = claimedLucky.has(points) ? 'claimed' : clover >= points ? 'ready' : '';
    return `<div class="lily ${state}" data-points="${points}">${icon(art)}<b>${points} Clover</b><span>${state === 'claimed' ? 'Claimed' : label}</span></div>`;
  }).join('');
  byId('claimAll').disabled = !luckyMilestones.some(([points]) => clover >= points && !claimedLucky.has(points));
}
for (const [name, amount] of rarities) {
  const button = document.createElement('button');
  button.textContent = `${name} +${amount}`;
  button.onclick = () => {
    const before = clover;
    clover += amount;
    renderLucky();
    play(byId('clovers'), 'cloverFly');
    byId('lilyTrack').querySelectorAll('.ready').forEach(lily => {
      if (Number(lily.dataset.points) > before) play(lily, 'hop');
    });
    byId('luckyResult').textContent = `+${amount} Clover`;
  };
  byId('rolls').append(button);
}
byId('claimAll').onclick = () => {
  const ready = luckyMilestones.filter(([points]) => clover >= points && !claimedLucky.has(points));
  ready.forEach(([points]) => claimedLucky.add(points));
  renderLucky();
  byId('luckyResult').textContent = ready.map(([, , label]) => label).join(' · ');
  play(byId('luckyResult'), 'pop');
};
byId('luckyGuide').onclick = () => showModal('Lucky Reward Guide', '<p>Roll during battle to earn Clover. Reach milestones and tap Claim All.</p>' +
  rarities.map(([name, amount]) => `<div class="prize">${name}<strong>+${amount} Clover</strong></div>`).join(''));

const questData = [
  [['Craft a Relic',1,1,20],['Win waves',3,5,20],['Roll in battle',6,10,20],['Defeat enemies',42,100,20],['Collect Clover',36,100,20]],
  [['Win waves',15,15,20],['Craft Relics',2,5,20],['Roll in battle',24,40,20],['Defeat enemies',235,500,20],['Collect Clover',36,300,20]],
  [['First victory',1,1,0],['Win 100 waves',17,100,0],['Collect Clover',36,1000,0]]
];
let questTab = 0;
const questClaimed = questData.map(() => new Set());
const chestClaimed = questData.map(() => new Set());
function renderQuest(animateMilestone = false) {
  const data = questData[questTab];
  const claimed = questClaimed[questTab];
  const stars = [...claimed].reduce((sum,i) => sum + data[i][3], 0);
  byId('questTimer').textContent = ['DAILY DEMO · 10h 24m','WEEKLY DEMO · 3d 10h','LIFETIME PROGRESS · DEMO'][questTab];
  [...byId('questTabs').children].forEach((button,i) => button.setAttribute('aria-pressed', i === questTab));
  byId('questMilestones').innerHTML = questTab === 2 ? '' : `<strong>★ ${stars}</strong>` +
    [20,40,60,80,100].map(n => `<button data-chest="${n}" ${stars < n || chestClaimed[questTab].has(n) ? 'disabled' : ''}>${icon('chest')}${chestClaimed[questTab].has(n) ? '✓' : n}</button>`).join('');
  byId('questList').innerHTML = data.map(([label,progress,target,points],i) =>
    `<div class="card task"><div class="taskTitle"><strong>${label}</strong><button data-claim="${i}" ${progress < target || claimed.has(i) ? 'disabled' : ''}>${claimed.has(i) ? 'Claimed' : points ? `Claim · ★${points}` : 'Claim'}</button></div>
    <div class="meter"><i style="width:${100 * progress / target}%"></i></div><p>${progress} / ${target}</p></div>`).join('');
  if (animateMilestone) byId('questMilestones').querySelectorAll('button:not(:disabled)').forEach(b => play(b,'pop'));
}
byId('questTabs').addEventListener('click', event => {
  const i = [...byId('questTabs').children].indexOf(event.target);
  if (i < 0) return;
  questTab = i;
  renderQuest();
});
byId('questList').onclick = event => {
  const button = event.target.closest('[data-claim]');
  if (!button || button.disabled) return;
  questClaimed[questTab].add(Number(button.dataset.claim));
  renderQuest(true);
};
byId('questMilestones').onclick = event => {
  const button = event.target.closest('[data-chest]');
  if (!button || button.disabled) return;
  chestClaimed[questTab].add(Number(button.dataset.chest));
  renderQuest();
  showModal('Milestone Chest', '<div class="prize pop"><strong>Milestone claimed</strong><span>' + icon('chest') + '</span></div><p>Reward content is illustrative in this demo.</p>');
};
renderQuest();
renderSpin();
renderLucky();
