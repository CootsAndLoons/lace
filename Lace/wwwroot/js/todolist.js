document.addEventListener("DOMContentLoaded", function () {
  var currentDateEl = document.getElementById("current-date");

  async function fetchTasks() {
    var date = calendar.getDate().toISOString().split("T")[0];
    var response = await fetch("/App?handler=TasksForList&date=" + date);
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
    updateToggleToday();
  }

  function updateToggleToday() {
    var toggleEl = document.getElementById("toggle-today");
    var calDate = calendar.getDate().toDateString();
    var today = new Date().toDateString();
    if (calDate === today) {
      toggleEl.style.visibility = "hidden";
    } else {
      toggleEl.style.visibility = "visible";
    }
  }

  updateDateLabel();

  document.getElementById("arrow-prev").addEventListener("click", function () {
    calendar.prev();
    updateDateLabel();
    fetchTasks();
  });

  document.getElementById("arrow-next").addEventListener("click", function () {
    calendar.next();
    updateDateLabel();
    fetchTasks();
  });

  document
    .getElementById("toggle-today")
    .addEventListener("click", function () {
      calendar.today();
      updateDateLabel();
      fetchTasks();
    });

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
