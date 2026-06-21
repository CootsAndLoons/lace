function showToastMessage(message) {
  var existing = document.querySelector(".toast-container");
  if (existing) existing.remove();

  var container = document.createElement("div");
  container.className = "toast-container";
  container.innerHTML =
    '<p class="toast-message">' +
    message +
    "</p>" +
    '<button class="toast-close">&times;</button>';
  document.body.appendChild(container);

  var closeBtn = container.querySelector(".toast-close");
  var timer;

  function hide() {
    clearTimeout(timer);
    container.style.visibility = "hidden";
    container.style.opacity = 0;
    container.style.transform = "translateX(20px)";
  }

  closeBtn.addEventListener("click", hide);
  container.style.visibility = "visible";
  container.style.opacity = 1;
  container.style.transform = "translateX(0)";
  timer = setTimeout(hide, 3000);
}
