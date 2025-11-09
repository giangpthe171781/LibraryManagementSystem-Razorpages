const connection = new signalR.HubConnectionBuilder()
    .withUrl("/accHub")
    .build();

connection.on("ReceiveAccountCreated", function (account) {
    console.log("New account created:", account);
    location.reload();
});

connection.on("ReceiveAccountUpdated", function (account) {
    console.log("Account updated:", account);
    location.reload();
});

connection.on("ReceiveAccountDeleted", function (id) {
    console.log("Account deleted:", id);
    location.reload();
});

connection.start().catch(function (err) {
    console.error("SignalR connection error:", err.toString());
});
