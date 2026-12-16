(function () {
    'use strict';

    if (typeof signalR === 'undefined') {
        return;
    }

    function updateNavbarDropdown(payload) {
        var listEl = document.getElementById('smsBroadcastList');
        var badgeEl = document.getElementById('smsBroadcastBadge');

        if (badgeEl) {
            var currentCount = parseInt(badgeEl.textContent || '0', 10);
            badgeEl.textContent = (isNaN(currentCount) ? 0 : currentCount) + 1;
        }

        if (!listEl) {
            return;
        }

        var itemLink = document.createElement('a');
        itemLink.href = '/BroadCast/Index';
        itemLink.className = 'dropdown-item';

        var media = document.createElement('div');
        media.className = 'media';

        var avatar = document.createElement('img');
        avatar.src = '/dist/img/user1-128x128.jpg';
        avatar.alt = 'User Avatar';
        avatar.className = 'img-size-50 mr-3 img-circle';
        media.appendChild(avatar);

        var body = document.createElement('div');
        body.className = 'media-body';

        var title = document.createElement('h3');
        title.className = 'dropdown-item-title';

        var starSpan = document.createElement('span');
        var starColor = payload.priority === 1
            ? 'text-danger'
            : (payload.priority === 2 ? 'text-warning' : 'text-muted');
        starSpan.className = 'float-right text-sm ' + starColor;

        var starIcon = document.createElement('i');
        starIcon.className = 'fas fa-star';
        starSpan.appendChild(starIcon);
        title.appendChild(starSpan);
        body.appendChild(title);

        var msgP = document.createElement('p');
        msgP.className = 'text-sm';
        msgP.textContent = payload.message || '';
        body.appendChild(msgP);

        var timeP = document.createElement('p');
        timeP.className = 'text-sm text-muted';
        var clockIcon = document.createElement('i');
        clockIcon.className = 'far fa-clock mr-1';
        timeP.appendChild(clockIcon);
        timeP.appendChild(document.createTextNode(' ' + (payload.completeTime || 'Just now')));
        body.appendChild(timeP);

        media.appendChild(body);
        itemLink.appendChild(media);

        var divider = document.createElement('div');
        divider.className = 'dropdown-divider';

        listEl.insertBefore(divider, listEl.firstChild);
        listEl.insertBefore(itemLink, divider);
    }

    function showLiveToast(payload) {
        if (typeof window.showSmsToast !== 'function') {
            return;
        }

        var priorityLabel = payload.priorityLabel ? '[' + payload.priorityLabel + '] ' : '';
        var toastType = payload.priority === 1 ? 'warning' : 'info';
        window.showSmsToast(toastType, 'New Broadcast ' + priorityLabel + ': ' + (payload.message || ''));
    }

    var connection = new signalR.HubConnectionBuilder()
        .withUrl('/broadcastHub')
        .withAutomaticReconnect()
        .build();

    connection.on('ReceiveBroadCast', function (payload) {
        if (!payload) {
            return;
        }
        updateNavbarDropdown(payload);
        showLiveToast(payload);
    });

    connection.start().catch(function () {
        // Connection retries automatically on reconnect or next page load
    });
})();
