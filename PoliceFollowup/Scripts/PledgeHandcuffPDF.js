(function () {
    'use strict';

    async function exportPledgeHandcuffPDF() {
        try {
            showLoadingIndicator();

            // Ensure libs
            await ensureLibrariesLoaded();

            const { jsPDF } = window.jspdf;
            const pdf = new jsPDF('p', 'mm', 'a4');

            const pageWidth = 210;
            const pageHeight = 297;
            const margin = 10;
            const usableWidth = pageWidth - (2 * margin);
            const usableHeight = pageHeight - (2 * margin);

            const original = document.getElementById('pdfContent');
            if (!original) {
                throw new Error('لم يتم العثور على محتوى PDF (pdfContent)');
            }

            // Clone into hidden wrapper
            const wrapper = document.createElement('div');
            wrapper.style.cssText = `
                position:absolute;
                left:-99999px;
                top:0;
                background:#ffffff;
                margin:0;
                padding:0;
            `;
            const cloned = original.cloneNode(true);
            wrapper.appendChild(cloned);
            document.body.appendChild(wrapper);

            await waitForImagesToLoad(wrapper);
            await delay(150);

            const canvas = await html2canvas(cloned, {
                scale: 2,
                useCORS: true,
                backgroundColor: '#ffffff',
                logging: false
            });

            document.body.removeChild(wrapper);

            const imgData = canvas.toDataURL('image/png', 1.0);
            const ratio = canvas.width / canvas.height;

            let imgW = usableWidth;
            let imgH = imgW / ratio;
            if (imgH > usableHeight) {
                imgH = usableHeight;
                imgW = imgH * ratio;
            }

            let pos = margin;
            let heightLeft = imgH;

            pdf.addImage(imgData, 'PNG', margin, pos, imgW, imgH);
            heightLeft -= (pageHeight - 2 * margin);

            while (heightLeft > 0) {
                pos = heightLeft - imgH + margin;
                pdf.addPage();
                pdf.addImage(imgData, 'PNG', margin, pos, imgW, imgH);
                heightLeft -= (pageHeight - 2 * margin);
            }

            // 🔹 Get ReportID and create filename
            const reportId = document.getElementById('reportId')?.value || 'report';
            const timestamp = new Date().getTime();
            var filename = (window.PledgeHandcuffFileName || `تعهد_وتسليم_قيد_الالكتروني_${reportId}.pdf`).trim();
            pdf.save(filename);

            hideLoadingIndicator();
        } catch (e) {
            console.error(e);
            hideLoadingIndicator();
            showErrorMessage('خطأ أثناء تصدير PDF: ' + e.message);
        }
    }

    // --- helpers (waitForImagesToLoad, delay, ensureLibrariesLoaded, show/hide loaders, etc.) ---
    // keep your existing helper implementations as they are

    function delay(ms) {
        return new Promise(r => setTimeout(r, ms));
    }

    function waitForImagesToLoad(container) {
        const imgs = container.getElementsByTagName('img');
        const promises = [];
        for (let img of imgs) {
            if (!img.complete) {
                promises.push(new Promise(res => {
                    img.onload = res;
                    img.onerror = res;
                }));
            }
        }
        return Promise.all(promises);
    }

    async function ensureLibrariesLoaded() {
        if (!window.jspdf) {
            await loadScript('https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js');
        }
        if (!window.html2canvas) {
            await loadScript('https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js');
        }
    }

    function loadScript(src) {
        return new Promise((resolve, reject) => {
            const s = document.createElement('script');
            s.src = src;
            s.onload = resolve;
            s.onerror = () => reject(new Error('فشل تحميل ' + src));
            document.head.appendChild(s);
        });
    }

    function showLoadingIndicator() {
        const loader = document.createElement('div');
        loader.id = 'pdfLoader';
        loader.style.cssText = `
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background: rgba(0, 0, 0, 0.7);
            display: flex;
            align-items: center;
            justify-content: center;
            z-index: 9999;
            direction: rtl;
        `;

        loader.innerHTML = `
            <div style="background: white; padding: 40px; border-radius: 15px; text-align: center; min-width: 300px;">
                <div style="width: 60px; height: 60px; border: 6px solid #f3f3f3; border-top: 6px solid #81715e; border-radius: 50%; margin: 0 auto 20px; animation: spin 1s linear infinite;"></div>
                <p style="color: #81715e; font-size: 20px; font-weight: bold; margin: 0;">جاري تصدير التقرير...</p>
            </div>
            <style>
                @keyframes spin {
                    0% { transform: rotate(0deg); }
                    100% { transform: rotate(360deg); }
                }
            </style>
        `;

        document.body.appendChild(loader);
    }

    function hideLoadingIndicator() {
        const loader = document.getElementById('pdfLoader');
        if (loader) {
            loader.remove();
        }
    }

    function showSuccessMessage(msg) {
        // Simple alert - you can customize this
        setTimeout(() => {
            alert(msg);
        }, 100);
    }

    function showErrorMessage(msg) {
        alert(msg);
    }

    // expose
    window.exportPledgeHandcuffPDF = exportPledgeHandcuffPDF;
    window.exportToPDF = exportPledgeHandcuffPDF; // keeps existing onclick working
})();