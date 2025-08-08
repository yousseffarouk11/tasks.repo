

const fortunes = [
  "You will forget a semicolon but JS will forgive you.",
  "You will write code that works on the first try.",
  "A missing bracket will haunt you.",
  "Your CSS bug will vanish mysteriously.",
  "You will find the bug in someone else’s code.",
  "A Stack Overflow answer will save your day.",
  "You will discover a new VS Code shortcut.",
  "Your next push will pass all tests.",
  "An AI assistant will complete your code.",
  "You will finally understand closures."
];


function showFortune() {
  const randomIndex = Math.floor(Math.random() * fortunes.length);
  const fortune = fortunes[randomIndex];
  

  document.getElementById("b").textContent = fortune;
}

