$(document).ready(function () {
    var debounceTimer = null;
    var activeRequest = null;

    function filterTableClientSide($input, searchTerm) {
        var targetSelector = $input.data('target');
        var $container = $(targetSelector);
        if ($container.length === 0) return;

        var colspan = parseInt($input.data('colspan'), 10) || 4;
        var emptyMessage = $input.data('empty-message') || 'No records found.';
        var ignoreLastCol = $input.data('ignore-last-col') !== false;
        var term = (searchTerm || '').trim().toLowerCase();

        var $tbody = $container.find('table tbody').first();
        var $rows = $tbody.find('tr').not('.no-results-row');
        var visibleCount = 0;

        $tbody.find('tr.no-results-row').remove();

        $rows.each(function () {
            var $row = $(this);
            var $cells = $row.find('td').not('[hidden]');
            if ($cells.length <= 1 && $row.find('td[colspan]').length > 0) {
                $row.toggle(term.length === 0);
                return;
            }

            var $searchableCells = ignoreLastCol && $cells.length > 1 ? $cells.slice(0, -1) : $cells;
            var rowText = $searchableCells.text().toLowerCase();
            var isMatch = term.length === 0 || rowText.indexOf(term) !== -1;

            $row.toggle(isMatch);
            if (isMatch) {
                visibleCount++;
            }
        });

        if (visibleCount === 0 && $rows.length > 0 && term.length > 0) {
            $tbody.append('<tr class="no-results-row"><td colspan="' + colspan + '" class="text-center text-muted py-3">' + emptyMessage + '</td></tr>');
        }
    }

    function loadFilteredResults($input, searchTerm, pageNo) {
        var searchUrl = $input.data('search-url');
        var targetSelector = $input.data('target');
        if (!searchUrl || !targetSelector) {
            filterTableClientSide($input, searchTerm);
            return;
        }

        if (activeRequest && activeRequest.readyState !== 4) {
            activeRequest.abort();
        }

        activeRequest = $.ajax({
            url: searchUrl,
            type: 'GET',
            data: {
                search: searchTerm,
                pageNo: pageNo || 1
            },
            success: function (html) {
                if (typeof html === 'string' && html.indexOf('<table') !== -1) {
                    $(targetSelector).html(html);
                } else {
                    filterTableClientSide($input, searchTerm);
                }
            },
            error: function (xhr, status) {
                if (status !== 'abort') {
                    filterTableClientSide($input, searchTerm);
                }
            }
        });
    }

    $(document).on('input change keyup search', '.live-search-input', function () {
        var $input = $(this);
        var searchTerm = $input.val();
        var clientOnly = $input.data('client-only') === true || $input.data('client-only') === 'true';

        filterTableClientSide($input, searchTerm);
        if (clientOnly) {
            return;
        }

        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(function () {
            loadFilteredResults($input, searchTerm, 1);
        }, 200);
    });

    $(document).on('click', '.live-search-container .btn-toolbar a', function (e) {
        var $container = $(this).closest('.live-search-container');
        var containerId = '#' + $container.attr('id');
        var $input = $('.live-search-input[data-target="' + containerId + '"]').first();
        if ($input.length === 0) return;

        var searchTerm = $input.val();
        if (searchTerm && searchTerm.trim().length > 0) {
            e.preventDefault();
            var href = $(this).attr('href') || '';
            var match = href.match(/pageNo=(\d+)/i);
            var pageNo = match ? parseInt(match[1], 10) : 1;
            loadFilteredResults($input, searchTerm, pageNo);
        }
    });
});
