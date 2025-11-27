document.addEventListener('DOMContentLoaded', function () {

    const table = document.getElementById('reportTable');
    const tbody = table.querySelector('tbody');
    const rows = Array.from(tbody.querySelectorAll('tr'));

    const searchInput = document.getElementById('clientSearch');
    const prevBtn = document.getElementById('prevPage');
    const nextBtn = document.getElementById('nextPage');
    const pageInfo = document.getElementById('clientPageInfo');
    const pageSizeSelect = document.getElementById('clientPageSize');

    const excelBtn = document.getElementById('excelDownload');
    const pdfBtn = document.getElementById('pdfDownload');

    let filteredRows = rows.slice();
    let currentPage = 1;
    let pageSize = parseInt(pageSizeSelect.value, 10) || 10;

    const AMOUNT_COL_INDEX = 12; // Amount Column

    // ⭐ DATE-TIME FORMATTER
    function getFormattedDateTime() {
        const d = new Date();
        let day = String(d.getDate()).padStart(2, '0');
        let month = String(d.getMonth() + 1).padStart(2, '0');
        let year = d.getFullYear();

        let hours = d.getHours();
        let minutes = String(d.getMinutes()).padStart(2, '0');
        let ampm = hours >= 12 ? "PM" : "AM";
        hours = hours % 12 || 12;

        return `${day}-${month}-${year} ${hours}-${minutes} ${ampm}`;
    }

    // ------------------------------------------
    // GRAND TOTAL
    // ------------------------------------------
    function calculateGrandTotal() {
        let gTotal = 0;
        rows.forEach(r => {
            let amount = parseFloat(r.children[AMOUNT_COL_INDEX].textContent) || 0;
            gTotal += amount;
        });
        document.getElementById("grandTotal").textContent = gTotal.toFixed(2);
    }

    // ------------------------------------------
    // PAGE TOTAL
    // ------------------------------------------
    function updatePageTotal(pageRows) {
        let total = 0;
        pageRows.forEach(r => {
            let amount = parseFloat(r.children[AMOUNT_COL_INDEX].textContent) || 0;
            total += amount;
        });
        document.getElementById("totalAmount").textContent = total.toFixed(2);
    }

    // ------------------------------------------
    // UPDATE SERIAL NUMBERS
    // ------------------------------------------
    function updateSrNumbers(visibleRows, startIndex) {
        visibleRows.forEach((r, i) => {
            const srCell = r.querySelector('.sr-col');
            if (srCell) srCell.textContent = (startIndex + i + 1);
        });
    }

    // ------------------------------------------
    // RENDER PAGE
    // ------------------------------------------
    function renderPage() {
        rows.forEach(r => r.style.display = "none");

        const total = filteredRows.length;
        const totalPages = Math.max(1, Math.ceil(total / pageSize));

        if (currentPage > totalPages) currentPage = totalPages;

        const startIdx = (currentPage - 1) * pageSize;
        const pageRows = filteredRows.slice(startIdx, startIdx + pageSize);

        pageRows.forEach(r => r.style.display = "");

        updateSrNumbers(pageRows, startIdx);
        updatePageTotal(pageRows);
        calculateGrandTotal();

        pageInfo.textContent = `Page ${currentPage} of ${totalPages}`;
        prevBtn.disabled = currentPage <= 1;
        nextBtn.disabled = currentPage >= totalPages;
    }

    // ------------------------------------------
    // SEARCH
    // ------------------------------------------
    function applySearch() {
        let q = searchInput.value.trim().toLowerCase();
        filteredRows = q ? rows.filter(r => r.textContent.toLowerCase().includes(q)) : rows.slice();
        currentPage = 1;
        renderPage();
    }

    // Pagination
    prevBtn.addEventListener("click", () => { currentPage--; renderPage(); });
    nextBtn.addEventListener("click", () => { currentPage++; renderPage(); });

    // Page size
    pageSizeSelect.addEventListener("change", () => {
        pageSize = parseInt(pageSizeSelect.value, 10);
        currentPage = 1;
        renderPage();
    });

    // Search
    searchInput.addEventListener("input", applySearch);

    // First Load
    renderPage();

    // ---------------------------------------------------------
    // ⭐ EXCEL EXPORT WITH TOP HEADER (Report Name + Date-Time)
    // ---------------------------------------------------------
    excelBtn.addEventListener('click', function () {

        let exportData = [];

        // ⭐ HEADER ROWS
        exportData.push(["TRANSACTION REPORT"]);
        exportData.push(["Generated On:", getFormattedDateTime()]);
        exportData.push([]); // spacing

        const headers = Array.from(table.querySelectorAll("thead th"))
            .map(th => th.textContent.trim());
        exportData.push(headers);

        let totalAmount = 0;

        filteredRows.forEach(r => {
            let row = Array.from(r.children).map(td => td.textContent.trim());

            let amount = parseFloat(r.children[AMOUNT_COL_INDEX].textContent) || 0;
            totalAmount += amount;

            exportData.push(row);
        });

        // ⭐ Add Total Row
        let totalRow = Array(headers.length).fill("");
        totalRow[AMOUNT_COL_INDEX] = "TOTAL : " + totalAmount.toFixed(2);
        exportData.push(totalRow);

        const ws = XLSX.utils.aoa_to_sheet(exportData);

        // STYLE title row
        ws["A1"].s = { font: { bold: true, sz: 18 } };
        ws["A2"].s = { font: { bold: true, sz: 12 } };

        // Auto Column width
        ws["!cols"] = headers.map(() => ({ wch: 18 }));

        const wb = XLSX.utils.book_new();
        XLSX.utils.book_append_sheet(wb, ws, "Report");

        let fileName = `Transaction_Report_${getFormattedDateTime()}.xlsx`;
        XLSX.writeFile(wb, fileName);
    });

    // ---------------------------------------------------------
    // ⭐ PDF EXPORT WITH HEADER
    // ---------------------------------------------------------
    pdfBtn.addEventListener('click', function () {

        const { jsPDF } = window.jspdf;
        const doc = new jsPDF('p', 'pt', 'a4');

        let columns = Array.from(table.querySelectorAll("thead th"))
            .map(th => th.textContent.trim());

        let rowsData = [];
        let totalAmount = 0;

        filteredRows.forEach(tr => {
            let row = Array.from(tr.children).map(td => td.textContent.trim());

            let amount = parseFloat(tr.children[AMOUNT_COL_INDEX].textContent) || 0;
            totalAmount += amount;

            rowsData.push(row);
        });

        // ⭐ Add Total Row
        let totalRow = Array(columns.length).fill("");
        totalRow[AMOUNT_COL_INDEX] = "TOTAL : " + totalAmount.toFixed(2);
        rowsData.push(totalRow);

        // ⭐ HEADER TEXT
        doc.setFontSize(16);
        doc.text("TRANSACTION REPORT", 40, 30);

        doc.setFontSize(10);
        doc.text("Generated On: " + getFormattedDateTime(), 40, 45);

        doc.autoTable({
            head: [columns],
            body: rowsData,
            startY: 60,
            styles: { fontSize: 8 },
            headStyles: { fillColor: [40, 40, 40] }
        });

        let fileName = `Transaction_Report_${getFormattedDateTime()}.pdf`;
        doc.save(fileName);
    });

});
