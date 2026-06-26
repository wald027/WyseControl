const API_BASE = "";

function showLoading(title, message) {

    document.getElementById("modalTitle").innerText =
        title;

    document.getElementById("modalMessage").innerText =
        message;

    document
        .getElementById("modalOverlay")
        .classList
        .remove("hidden");
}

function hideLoading() {

    document
        .getElementById("modalOverlay")
        .classList
        .add("hidden");
}

async function loadStatus() {

    try {

        const response =
            await fetch(`${API_BASE}/api/status`);

        const data =
            await response.json();

        document.getElementById("vpnStatus").innerText =
            data.vpnConnected
                ? "Connected"
                : "Disconnected";

        document.getElementById("routingMode").innerText =
            data.routingMode;

        document.getElementById("publicIp").innerText =
            data.publicIp;

        if (data.downloads) {

            const downloadState =
                data.downloads.state
                    || data.downloads.State
                    || "-";

            const activeDownloads =
                data.downloads.activeDownloads
                    ?? data.downloads.ActiveDownloads
                    ?? 0;

            const downloadsRunning =
                data.downloads.running
                    ?? data.downloads.Running
                    ?? false;

            document.getElementById("downloadState").innerText =
                downloadState;

            document.getElementById("downloadStatus").innerText =
                downloadsRunning
                    ? "Running"
                    : "Stopped";

            document.getElementById("downloadActive").innerText =
                `${activeDownloads} torrents`;

            document.getElementById("downloadSpeed").innerText =
                data.downloads.downloadSpeed;

            document.getElementById("uploadSpeed").innerText =
                data.downloads.uploadSpeed;

            await loadDownloads();
        }

        document.getElementById("cpu").innerText =
            `${data.cpuUsage}%`;

        document.getElementById("memory").innerText =
            `${data.memoryUsage}%`;

        document.getElementById("uptime").innerText =
            data.uptime;

        document.getElementById("lastUpdated").innerText =
            new Date(data.timestamp)
                .toLocaleString();

        if (data.traffic) {

            document.getElementById("todayTraffic").innerText =
                data.traffic.today.replace("Today: ", "");

            document.getElementById("monthTraffic").innerText =
                data.traffic.month.replace(/^.*?: /, "");

            document.getElementById("totalTraffic").innerText =
                data.traffic.total.replace(/^.*?: /, "");
        }
    }
    catch (error) {

        console.error(error);
    }
}

async function enableVpn() {

    showLoading(
        "Switching Route",
        "Routing traffic through VPN..."
    );

    try {

        const response =
            await fetch(
                `${API_BASE}/api/vpn/on`,
                {
                    method: "POST"
                });

        if (!response.ok) {
            throw new Error(
                "Failed to enable VPN routing");
        }

        await new Promise(
            resolve => setTimeout(resolve, 2000));

        await loadStatus();
    }
    catch (error) {

        alert(error.message);
    }
    finally {

        hideLoading();
    }
}

async function disableVpn() {

    showLoading(
        "Switching Route",
        "Routing traffic through WAN..."
    );

    try {

        const response =
            await fetch(
                `${API_BASE}/api/vpn/off`,
                {
                    method: "POST"
                });

        if (!response.ok) {
            throw new Error(
                "Failed to enable WAN routing");
        }

        await new Promise(
            resolve => setTimeout(resolve, 2000));

        await loadStatus();
    }
    catch (error) {

        alert(error.message);
    }
    finally {

        hideLoading();
    }
}

async function rebootWyse() {

    const confirmed =
        confirm(
            "Are you sure you want to reboot the Wyse?"
        );

    if (!confirmed) {
        return;
    }

    showLoading(
        "Rebooting Wyse",
        "The device is restarting..."
    );

    try {

        await fetch(
            `${API_BASE}/api/system/reboot`,
            {
                method: "POST"
            });
    }
    catch {

    }
}

async function startDownloads() {

    showLoading(
        "Starting Downloads",
        "Resuming qBittorrent torrents..."
    );

    try {

        const response =
            await fetch(
                `${API_BASE}/api/downloads/start`,
                {
                    method: "POST"
                });

        if (!response.ok) {
            throw new Error(
                "Failed to start downloads");
        }

        await loadStatus();
    }
    catch (error) {

        alert(error.message);
    }
    finally {

        hideLoading();
    }
}

async function stopDownloads() {

    showLoading(
        "Stopping Downloads",
        "Pausing qBittorrent torrents..."
    );

    try {

        const response =
            await fetch(
                `${API_BASE}/api/downloads/stop`,
                {
                    method: "POST"
                });

        if (!response.ok) {
            throw new Error(
                "Failed to stop downloads");
        }

        await loadStatus();
    }
    catch (error) {

        alert(error.message);
    }
    finally {

        hideLoading();
    }
}

async function loadDownloads() {

    const response =
        await fetch(`${API_BASE}/api/downloads/list`);

    if (!response.ok) {
        throw new Error(
            "Failed to load downloads");
    }

    const downloads =
        await response.json();

    renderDownloads(
        downloads);
}

function renderDownloads(downloads) {

    const container =
        document.getElementById("downloadList");

    container.innerHTML =
        "";

    if (!downloads.length) {

        const empty =
            document.createElement("div");

        empty.className =
            "download-empty";

        empty.innerText =
            "No downloads";

        container.appendChild(
            empty);

        return;
    }

    for (const download of downloads) {

        container.appendChild(
            createDownloadElement(
                download));
    }
}

function createDownloadElement(download) {

    const item =
        document.createElement("div");

    item.className =
        "download-item";

    const title =
        document.createElement("div");

    title.className =
        "download-title";

    title.innerText =
        download.name;

    const progress =
        document.createElement("div");

    progress.className =
        "download-progress";

    const progressBar =
        document.createElement("div");

    progressBar.style.width =
        `${Math.round(download.progress * 100)}%`;

    progress.appendChild(
        progressBar);

    const meta =
        document.createElement("div");

    meta.className =
        "download-meta";

    meta.innerText =
        `${Math.round(download.progress * 100)}% - ${download.state} - ${download.downloadSpeed} - ETA ${download.eta}`;

    const actions =
        document.createElement("div");

    actions.className =
        "download-actions";

    actions.appendChild(
        createDownloadButton(
            "Pause",
            "btn-warning",
            () => pauseDownload(download.hash)));

    actions.appendChild(
        createDownloadButton(
            "Resume",
            "btn-primary",
            () => resumeDownload(download.hash)));

    actions.appendChild(
        createDownloadButton(
            "Delete",
            "btn-danger",
            () => deleteDownload(download.hash)));

    item.appendChild(
        title);

    item.appendChild(
        progress);

    item.appendChild(
        meta);

    item.appendChild(
        actions);

    return item;
}

function createDownloadButton(label, buttonClass, onClick) {

    const button =
        document.createElement("button");

    button.className =
        `btn ${buttonClass} btn-small`;

    button.innerText =
        label;

    button.onclick =
        onClick;

    return button;
}

async function pauseDownload(hash) {

    await executeDownloadAction(
        "Pausing Download",
        "Pausing selected torrent...",
        `/api/downloads/pause/${encodeURIComponent(hash)}`,
        "POST");
}

async function resumeDownload(hash) {

    await executeDownloadAction(
        "Resuming Download",
        "Resuming selected torrent...",
        `/api/downloads/resume/${encodeURIComponent(hash)}`,
        "POST");
}

async function deleteDownload(hash) {

    const confirmed =
        confirm(
            "Remove this torrent from qBittorrent?"
        );

    if (!confirmed) {
        return;
    }

    await executeDownloadAction(
        "Deleting Download",
        "Removing selected torrent...",
        `/api/downloads/${encodeURIComponent(hash)}`,
        "DELETE");
}

async function executeDownloadAction(title, message, url, method) {

    showLoading(
        title,
        message);

    try {

        const response =
            await fetch(
                `${API_BASE}${url}`,
                {
                    method: method
                });

        if (!response.ok) {
            throw new Error(
                "Download action failed");
        }

        await loadStatus();
    }
    catch (error) {

        alert(error.message);
    }
    finally {

        hideLoading();
    }
}

loadStatus();

setInterval(
    loadStatus,
    10000);

if ("serviceWorker" in navigator) {

    navigator.serviceWorker
        .register("/service-worker.js")
        .then(() =>
            console.log(
                "Service Worker registered"))
        .catch(error =>
            console.error(
                "Service Worker error",
                error));
}
