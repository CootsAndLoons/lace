var calendar;
var datepicker;
var coll = document.getElementsByClassName("collapsible");

document.addEventListener("DOMContentLoaded", function () {
  var calendarEl = document.getElementById("calendar");
  calendar = new FullCalendar.Calendar(calendarEl, {
    initialView: "timeGridDay",
    headerToolbar: false,
    allDaySlot: false,
    nowIndicator: true,
    dateClick: function (info) {},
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
  fetchTasks();

  var clockEl = document.getElementById("clock");
  clockEl.innerHTML = '<p id="clock-date"></p><p id="clock-time"></p>';
  var clockDateEl = document.getElementById("clock-date");
  var clockTimeEl = document.getElementById("clock-time");
  function updateClock() {
    var now = new Date();
    var date = String(now.getDate()).padStart(2, "0");
    var month = now.toLocaleString("default", { month: "long" });
    clockDateEl.textContent = date + " " + month;
    clockTimeEl.textContent = String(now.getHours()).padStart(2, "0") + ":" + String(now.getMinutes()).padStart(2, "0") + ":" + String(now.getSeconds()).padStart(2, "0");
  }
  updateClock();
  setInterval(updateClock, 1000);
});
