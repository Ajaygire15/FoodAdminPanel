// ✅ simpleTable.js (Reusable Table Logic with Row Number & Record Count)
function setupSimpleTable(tableId, searchId, paginationId, rowsPerPage = 5, recordCountId = null) {
    const table = document.getElementById(tableId);
    const searchBox = document.getElementById(searchId);
    const pagination = document.getElementById(paginationId);
    const recordCount = recordCountId ? document.getElementById(recordCountId) : null;

    if (!table || !searchBox || !pagination) {
        console.error("❌ setupSimpleTable: Missing table or controls.");
        return;
    }

    const rows = Array.from(table.querySelectorAll("tbody tr"));
    let currentPage = 1;
    let filteredRows = [...rows];

    // ✅ Add numbering column automatically
    function updateRowNumbers() {
        filteredRows.forEach((row, index) => {
            const rowNumberCell = row.querySelector("td.row-number");
            if (rowNumberCell) {
                rowNumberCell.textContent = index + 1;
            } else {
                const numberCell = document.createElement("td");
                numberCell.classList.add("row-number");
                numberCell.textContent = index + 1;
                row.insertBefore(numberCell, row.firstElementChild);
            }
        });
    }

    function renderTable() {
        const start = (currentPage - 1) * rowsPerPage;
        const end = start + rowsPerPage;
        rows.forEach(r => (r.style.display = "none"));
        filteredRows.slice(start, end).forEach(r => (r.style.display = ""));

        // ✅ Update numbering & record count display
        updateRowNumbers();
        updateRecordCount(start, end);
        renderPagination();
    }

    // ✅ Display total records and visible range
    function updateRecordCount(start, end) {
        if (recordCount) {
            const total = filteredRows.length;
            const from = total === 0 ? 0 : start + 1;
            const to = Math.min(end, total);
            recordCount.textContent = `Showing ${from}-${to} of ${total} records`;
        }
    }

    function renderPagination() {
        pagination.innerHTML = "";
        const totalPages = Math.ceil(filteredRows.length / rowsPerPage);
        for (let i = 1; i <= totalPages; i++) {
            const li = document.createElement("li");
            li.className = `page-item ${i === currentPage ? "active" : ""}`;
            li.innerHTML = `<a class='page-link' href='#'>${i}</a>`;
            li.addEventListener("click", e => {
                e.preventDefault();
                currentPage = i;
                renderTable();
            });
            pagination.appendChild(li);
        }
    }

    // ✅ Search filter
    searchBox.addEventListener("input", function () {
        const query = this.value.toLowerCase();
        filteredRows = rows.filter(r => r.textContent.toLowerCase().includes(query));
        currentPage = 1;
        renderTable();
    });

    // ✅ Column sorting
    document.querySelectorAll(`#${tableId} th[data-column]`).forEach(th => {
        th.addEventListener("click", () => {
            const columnIndex = th.dataset.column;
            const asc = th.classList.toggle("asc");
            filteredRows.sort((a, b) => {
                const textA = a.children[columnIndex].textContent.trim();
                const textB = b.children[columnIndex].textContent.trim();
                return asc
                    ? textA.localeCompare(textB, undefined, { numeric: true })
                    : textB.localeCompare(textA, undefined, { numeric: true });
            });
            renderTable();
        });
    });

    renderTable();
    console.log("✅ setupSimpleTable initialized successfully");
}
