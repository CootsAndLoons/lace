function ShowOverlay(itemType) {
  document.getElementById("content-" + itemType).classList.remove("hidden");
  document.getElementById("overlay").classList.remove("hidden");
}

function CloseOverlay() {
  document
    .querySelectorAll(".overlay-content")
    .forEach((el) => el.classList.add("hidden"));
  document.getElementById("overlay").classList.add("hidden");
}

document.addEventListener("contextmenu", function (e) {
  e.preventDefault();
  ShowOverlay("options");
});

document.getElementById("overlay").addEventListener("click", function (e) {
  if (e.target === this) CloseOverlay();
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

document.addEventListener("DOMContentLoaded", function () {
  var calendarEl = document.getElementById("calendar");
  var currentDateEl = document.getElementById("current-date");
  var calendar = new FullCalendar.Calendar(calendarEl, {
    initialView: "timeGridDay",
    headerToolbar: false,
    dateClick: function (info) {
      alert(info.date);
    },
  });
  calendar.render();

  async function fetchTasks() {
    var date = calendar.getDate().toISOString().split("T")[0];
    var response = await fetch("/App?handler=TasksForList&date=" + date);
    var items = await response.json();
    console.log(items);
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

  document.getElementById("btn-today").addEventListener("click", function () {
    calendar.today();
    updateDateLabel();
    fetchTasks();
  });
});
