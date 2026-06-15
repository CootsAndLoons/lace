var currentDateEl;

async function fetchTasks() {
  var date = calendar.getDate();
  var formatDate =
    date.getFullYear() +
    "-" +
    String(date.getMonth() + 1).padStart(2, "0") +
    "-" +
    String(date.getDate()).padStart(2, "0");

  var response = await fetch("/App?handler=TasksForList&date=" + formatDate);
  var items = await response.json();
  document.getElementById("todolist-items").innerHTML = items
    .map(function (item) {
      return '<p class="todolist-item">' + item.title + "</p>";
    })
    .join("");
}

function updateDateLabel() {
  if (currentDateEl) {
    currentDateEl.textContent = calendar.getDate().toLocaleDateString();
  }
}

document.addEventListener("DOMContentLoaded", function () {
  currentDateEl = document.getElementById("current-date");

  updateDateLabel();

  document
    .querySelector("#content-addItem form")
    .addEventListener("submit", function (e) {
      e.preventDefault();
      var formData = new FormData(this);
      fetch("/App?handler=CreateTask", {
        method: "POST",
        body: formData,
      }).then(function (response) {
        if (response.ok) {
          CloseOverlay();
          fetchTasks();
        }
      });
    });
});
