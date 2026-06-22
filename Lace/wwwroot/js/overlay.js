var collectionsToggle = document.getElementById("collections-toggle");
var voiceInputToggle = document.getElementById("voice-input-toggle");
var settingsToggle = document.getElementById("settings-toggle");

var collectionsWindow = document.getElementById("content-collections");
var settingsWindow = document.getElementById("content-settings");
var voiceInputWindow = document.getElementById("content-voiceinput");

function ShowOverlay(mode) {
  var overlay = document.getElementById("overlay");
  var sidebar = document.getElementById("overlay-sidebar");

  document.querySelectorAll(".overlay-content").forEach((el) => el.classList.add("hidden"));

  if (mode === "addItem") {
    sidebar.classList.add("hidden");
    document.getElementById("content-addItem").classList.remove("hidden");
  } else if (mode === "addList") {
    sidebar.classList.add("hidden");
    document.getElementById("content-addList").classList.remove("hidden");
  } else if (mode === "addCollectionItem") {
    sidebar.classList.add("hidden");
    document.getElementById("content-addCollectionItem").classList.remove("hidden");
  } else {
    sidebar.classList.remove("hidden");
    ClearSelection();
    voiceInputToggle.classList.add("selected");
    voiceInputWindow.classList.remove("hidden");
  }

  overlay.classList.remove("hidden");
}

function CloseOverlay() {
  document.getElementById("overlay-sidebar").classList.add("hidden");
  document.querySelectorAll(".overlay-content").forEach((el) => el.classList.add("hidden"));
  document.getElementById("overlay").classList.add("hidden");
}

document.addEventListener("contextmenu", function (e) {
  e.preventDefault();
  ShowOverlay("sidebar");
});

document.getElementById("overlay").addEventListener("click", function (e) {
  if (e.target === this) CloseOverlay();
});

voiceInputToggle.addEventListener("click", function () {
  ClearSelection();
  voiceInputToggle.classList.add("selected");
  collectionsWindow.classList.add("hidden");
  settingsWindow.classList.add("hidden");
  voiceInputWindow.classList.remove("hidden");
});

collectionsToggle.addEventListener("click", function () {
  ClearSelection();
  collectionsToggle.classList.add("selected");
  voiceInputWindow.classList.add("hidden");
  settingsWindow.classList.add("hidden");
  collectionsWindow.classList.remove("hidden");
});

settingsToggle.addEventListener("click", function () {
  ClearSelection();
  settingsToggle.classList.add("selected");
  voiceInputWindow.classList.add("hidden");
  collectionsWindow.classList.add("hidden");
  settingsWindow.classList.remove("hidden");
});

function ClearSelection() {
  collectionsToggle.classList.remove("selected");
  voiceInputToggle.classList.remove("selected");
  settingsToggle.classList.remove("selected");
}

document.getElementById("voice-input-send").addEventListener("click", async function () {
  var input = document.getElementById("voice-input-text");
  var text = input.value.trim();
  if (!text) return;

  var now = new Date();
  var currentDate = now.getFullYear() + "-" + String(now.getMonth() + 1).padStart(2, "0") + "-" + String(now.getDate()).padStart(2, "0");
  var currentTime = String(now.getHours()).padStart(2, "0") + ":" + String(now.getMinutes()).padStart(2, "0");

  var extractResponse;
  try {
    extractResponse = await fetch("http://localhost:8081/api/process", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ input: text, currentDate: currentDate, currentTime: currentTime }),
    });
  } catch (e) {
    showToastMessage("Model isn't deployed.");
    return;
  }

  if (!extractResponse.ok) {
    showToastMessage("Failed to process input.");
    return;
  }

  var extracted = await extractResponse.json();
  var token = document.querySelector('input[name="__RequestVerificationToken"]').value;

  var saveResponse = await fetch("/?handler=ProcessApiResponse", {
    method: "POST",
    headers: { "Content-Type": "application/json", "RequestVerificationToken": token },
    body: JSON.stringify(extracted),
  });

  if (saveResponse.ok) {
    var result = await saveResponse.json();
    if (result.intent === "CreateCollection" || result.intent === "CreateAndApplyCollection") {
      location.reload();
    } else {
      input.value = "";
      CloseOverlay();
      fetchTasks();
    }
  } else {
    showToastMessage("Failed to save.");
  }
});
