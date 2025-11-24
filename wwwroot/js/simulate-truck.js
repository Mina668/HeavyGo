setInterval(() => {
    let lat = 30.0444 + (Math.random() * 0.02);
    let lng = 31.2357 + (Math.random() * 0.02);

    fetch("/trackingHub", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ lat, lng })
    });
}, 3000);
