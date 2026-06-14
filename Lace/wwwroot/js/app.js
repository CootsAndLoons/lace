var calendar;
var datepicker;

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
    allDaySlot: false,
    nowIndicator: true,
    dateClick: function (info) {
      alert(info.date);
    },
  });
  calendar.render();

  var now = new Date();
  var hours = String(now.getHours()).padStart(2, "0");
  var minutes = String(now.getMinutes()).padStart(2, "0");
  calendar.scrollToTime(hours + ":" + minutes + ":00");

  var datepickerEl = document.getElementById("datepicker");
  datepicker = new FullCalendar.Calendar(datepickerEl, {
    initialView: "dayGridMonth",
    headerToolbar: {
      left: "prev",
      center: "title",
      right: "next",
    },
    dateClick: function (info) {
      var prev = datepickerEl.querySelector(".fc-day-selected");
      if (prev) prev.classList.remove("fc-day-selected");
      info.dayEl.classList.add("fc-day-selected");

      calendar.gotoDate(info.dateStr);
      updateDateLabel();
      fetchTasks();
    },
  });
  datepicker.render();
});
