const connection = new signalR.HubConnectionBuilder()
    .withUrl("/newsHub")
    .build();

connection.on("ReceiveNewsArticleAdded", function (newsArticle) {
    console.log("Added:", newsArticle);
    location.reload();
});

connection.on("ReceiveNewsArticleUpdated", function (newsArticle) {
    console.log("Updated:", newsArticle);
    location.reload();
});

connection.on("ReceiveNewsArticleDeleted", function (id) {
    console.log("Deleted:", id);
    $("#news-row-" + id).remove();
});

connection.start().catch(function (err) {
    console.error("SignalR connection error:", err.toString());
});
