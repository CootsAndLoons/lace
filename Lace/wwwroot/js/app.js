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
  fetchTasks();
});
