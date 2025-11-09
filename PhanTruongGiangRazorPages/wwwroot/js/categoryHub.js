const catConnection = new signalR.HubConnectionBuilder()
    .withUrl("/newsHub")
    .build();

catConnection.on("ReceiveCategoryAdded", function (category) {
    console.log("Category added:", category);
    location.reload();
});


catConnection.on("ReceiveCategoryUpdated", function (category) {
    console.log("Category updated:", category);
    location.reload();
});

catConnection.on("ReceiveCategoryDeleted", function (id) {
    console.log("Category deleted:", id);
    location.reload();
});

catConnection.start().catch(function (err) {
    console.error("SignalR connection error:", err.toString());
});


