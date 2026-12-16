$(document).ready(function () {
    var debounceTimer = null;
    var activeRequest = null;

    function filterTableClientSide(searchTerm) {
        var term = (searchTerm || '').trim().toLowerCase();
        var $tbody = $('#subjectTableContainer table tbody');
        var $rows = $tbody.find('tr').not('.no-results-row');
        var visibleCount = 0;

        $tbody.find('tr.no-results-row').remove();

        $rows.each(function () {
            var $row = $(this);
            if ($row.find('td').length <= 1) {
                $row.toggle(term.length === 0);
                return;
            }
            var rowText = $row.find('td:lt(3)').text().toLowerCase();
            var isMatch = term.length === 0 || rowText.indexOf(term) !== -1;
            $row.toggle(isMatch);
            if (isMatch) {
                visibleCount++;
            }
        });

        if (visibleCount === 0 && $rows.length > 0 && term.length > 0) {
            $tbody.append('<tr class="no-results-row"><td colspan="4" class="text-center text-muted py-3">No subjects found.</td></tr>');
        }
    }

    function loadFilteredSubjects(searchTerm, pageNo) {
        if (activeRequest && activeRequest.readyState !== 4) {
            activeRequest.abort();
        }

        activeRequest = $.ajax({
            url: '/Subject/Search',
            type: 'GET',
            data: {
                search: searchTerm,
                pageNo: pageNo || 1
            },
            success: function (html) {
                if (typeof html === 'string' && html.indexOf('<table') !== -1) {
                    $('#subjectTableContainer').html(html);
                } else {
                    filterTableClientSide(searchTerm);
                }
            },
            error: function (xhr, status) {
                if (status !== 'abort') {
                    filterTableClientSide(searchTerm);
                }
            }
        });
    }

    $(document).on('input change keyup search', '#subjectSearchInput', function () {
        var searchTerm = $(this).val();
        filterTableClientSide(searchTerm);

        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(function () {
            loadFilteredSubjects(searchTerm, 1);
        }, 200);
    });

    $(document).on('click', '#subjectTableContainer .btn-toolbar a', function (e) {
        var searchTerm = $('#subjectSearchInput').val();
        if (searchTerm && searchTerm.trim().length > 0) {
            e.preventDefault();
            var href = $(this).attr('href') || '';
            var match = href.match(/pageNo=(\d+)/i);
            var pageNo = match ? parseInt(match[1], 10) : 1;
            loadFilteredSubjects(searchTerm, pageNo);
        }
    });
});
