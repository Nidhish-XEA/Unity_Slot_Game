const symbols = [
  { name: 'CHERRY', color: '#ff3348', background: '#401821', payout: 3 },
  { name: 'LEMON', color: '#ffe038', background: '#403a1d', payout: 4 },
  { name: 'BELL', color: '#ffa133', background: '#3f2a1d', payout: 6 },
  { name: 'GEM', color: '#5cd6ff', background: '#1f3543', payout: 10 },
  { name: 'SEVEN', color: '#ed33ff', background: '#3b1b43', payout: 20 },
  { name: 'WILD', color: '#8cff99', background: '#243d2b', payout: 50, wild: true }
];

let credits = 500;
const wager = 25;
const reels = [...document.querySelectorAll('.reel')];
const creditsEl = document.querySelector('#credits');
const resultEl = document.querySelector('#result');
const spinButton = document.querySelector('#spin-button');

spinButton.addEventListener('click', spin);
updateHud('Ready to spin.');

async function spin() {
  if (credits < wager) {
    updateHud('Not enough credits to spin.');
    return;
  }

  credits -= wager;
  spinButton.disabled = true;
  updateHud('Spinning...');

  const outcome = reels.map(() => symbols[Math.floor(Math.random() * symbols.length)]);

  await Promise.all(reels.map((reel, index) => animateReel(reel, outcome[index], 900 + index * 350)));

  const payout = evaluate(outcome);
  credits += payout.creditsWon;
  updateHud(payout.message);
  spinButton.disabled = false;
}

function animateReel(reel, target, duration) {
  return new Promise(resolve => {
    const started = performance.now();
    let nextTick = 0;
    reel.classList.add('spinning');

    function frame(now) {
      const elapsed = now - started;
      const progress = Math.min(elapsed / duration, 1);
      const tickDelay = 40 + progress * 145;

      if (now >= nextTick) {
        paintSymbol(reel, symbols[Math.floor(Math.random() * symbols.length)]);
        nextTick = now + tickDelay;
      }

      if (elapsed < duration) {
        requestAnimationFrame(frame);
        return;
      }

      paintSymbol(reel, target);
      reel.classList.remove('spinning');
      reel.animate(
        [{ transform: 'scale(1.14)' }, { transform: 'scale(1)' }],
        { duration: 180, easing: 'ease-out' }
      );
      resolve();
    }

    requestAnimationFrame(frame);
  });
}

function evaluate(outcome) {
  const exact = outcome.every(symbol => symbol.name === outcome[0].name);
  if (exact) {
    const creditsWon = wager * outcome[0].payout;
    const message = outcome[0].name === 'WILD'
      ? `Triple Wild jackpot! +${creditsWon} credits`
      : `Three ${outcome[0].name}s! +${creditsWon} credits`;
    return { creditsWon, message };
  }

  const nonWild = outcome.filter(symbol => !symbol.wild);
  if (nonWild.length > 0 && nonWild.every(symbol => symbol.name === nonWild[0].name) && nonWild.length < outcome.length) {
    const creditsWon = wager * nonWild[0].payout * 2;
    return { creditsWon, message: `Wild bonus: ${nonWild[0].name} match doubled! +${creditsWon} credits` };
  }

  return { creditsWon: 0, message: 'No match. Try again.' };
}

function paintSymbol(reel, symbol) {
  reel.textContent = symbol.name;
  reel.style.color = symbol.color;
  reel.style.background = symbol.background;
}

function updateHud(message) {
  creditsEl.textContent = `Credits: ${credits} | Wager: ${wager}`;
  resultEl.textContent = message;
}
