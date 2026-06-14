var calendar;

function ShowOverlay(mode) {
  var overlay = document.getElementById("overlay");
  var sidebar = document.getElementById("overlay-sidebar");

  document
    .querySelectorAll(".overlay-content")
    .forEach((el) => el.classList.add("hidden"));

  if (mode === "addItem") {
    sidebar.classList.add("hidden");
    document.getElementById("content-addItem").classList.remove("hidden");
  } else {
    sidebar.classList.remove("hidden");
  }

  overlay.classList.remove("hidden");
}

function CloseOverlay() {
  document.getElementById("overlay-sidebar").classList.add("hidden");
  document
    .querySelectorAll(".overlay-content")
    .forEach((el) => el.classList.add("hidden"));
  document.getElementById("overlay").classList.add("hidden");
}

document.addEventListener("contextmenu", function (e) {
  e.preventDefault();
  ShowOverlay("sidebar");
});

document.getElementById("overlay").addEventListener("click", function (e) {
  if (e.target === this) CloseOverlay();
});

document.addEventListener("DOMContentLoaded", function () {
  var calendarEl = document.getElementById("calendar");
  calendar = new FullCalendar.Calendar(calendarEl, {
    initialView: "timeGridDay",
    headerToolbar: false,
    dateClick: function (info) {
      alert(info.date);
    },
  });
  calendar.render();
});
