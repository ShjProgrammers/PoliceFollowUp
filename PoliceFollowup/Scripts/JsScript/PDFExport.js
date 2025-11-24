// File: Scripts/JsScript/ConvictFilePDF.js

(function () {
    'use strict';

    /**
     * Export Convict File to PDF
     */
    async function exportConvictFilePDF() {
        try {
            showLoadingIndicator();

            // Ensure libraries are loaded
            await ensureLibrariesLoaded();

            const { jsPDF } = window.jspdf;
            const pdf = new jsPDF('p', 'mm', 'a4');

            const pageWidth = 210;
            const pageHeight = 297;
            const margin = 10;
            const maxHeight = pageHeight - (2 * margin); // Maximum content height per page

            const original = document.getElementById('pdfContent');
            if (!original) {
                throw new Error('لم يتم العثور على محتوى PDF (pdfContent)');
            }

            // Find all pdf-page divs
            const pages = original.querySelectorAll('.pdf-page');

            if (pages.length === 0) {
                throw new Error('لم يتم العثور على صفحات PDF');
            }

            let isFirstPage = true;

            // Process each page separately
            for (let i = 0; i < pages.length; i++) {
                const page = pages[i];

                // Clone into hidden wrapper
                const wrapper = document.createElement('div');
                wrapper.style.cssText = `
                    position: absolute;
                    left: -99999px;
                    top: 0;
                    background: #ffffff;
                    margin: 0;
                    padding: 0;
                `;
                const cloned = page.cloneNode(true);
                wrapper.appendChild(cloned);
                document.body.appendChild(wrapper);

                // Wait for images to load
                await waitForImagesToLoad(wrapper);
                await delay(150);

                // Capture as canvas
                const canvas = await html2canvas(cloned, {
                    scale: 2,
                    useCORS: true,
                    backgroundColor: '#ffffff',
                    logging: false,
                    width: 900,
                    windowWidth: 900
                });

                // Remove wrapper
                document.body.removeChild(wrapper);

                const imgData = canvas.toDataURL('image/png', 1.0);
                const imgWidth = pageWidth - (2 * margin);
                const imgHeight = (canvas.height * imgWidth) / canvas.width;

                // Check if content needs to be split across multiple pages
                if (imgHeight > maxHeight) {
                    // Calculate how many pages we need
                    const numPages = Math.ceil(imgHeight / maxHeight);

                    for (let pageNum = 0; pageNum < numPages; pageNum++) {
                        // Add new page if not first
                        if (!isFirstPage) {
                            pdf.addPage();
                        }
                        isFirstPage = false;

                        // Calculate the portion of the image to show on this page
                        const sourceY = (pageNum * maxHeight * canvas.width) / imgWidth;
                        const sourceHeight = Math.min(
                            (maxHeight * canvas.width) / imgWidth,
                            canvas.height - sourceY
                        );

                        // Create a temporary canvas for this page's content
                        const pageCanvas = document.createElement('canvas');
                        pageCanvas.width = canvas.width;
                        pageCanvas.height = sourceHeight;

                        const pageCtx = pageCanvas.getContext('2d');
                        pageCtx.drawImage(
                            canvas,
                            0, sourceY,
                            canvas.width, sourceHeight,
                            0, 0,
                            canvas.width, sourceHeight
                        );

                        const pageImgData = pageCanvas.toDataURL('image/png', 1.0);
                        const pageImgHeight = (sourceHeight * imgWidth) / canvas.width;

                        // Add image to PDF
                        pdf.addImage(pageImgData, 'PNG', margin, margin, imgWidth, pageImgHeight);
                    }
                } else {
                    // Content fits on one page
                    if (!isFirstPage) {
                        pdf.addPage();
                    }
                    isFirstPage = false;

                    // Add image to PDF
                    pdf.addImage(imgData, 'PNG', margin, margin, imgWidth, imgHeight);
                }
            }

            // Get ReportID and create filename (without timestamp)
            const reportId = document.getElementById('reportId')?.value || 'report';
            const convictName = getConvictName();
            const filename = `ملف_محكوم_${convictName}_${reportId}.pdf`;

            pdf.save(filename);

            hideLoadingIndicator();
            showSuccessMessage('تم تصدير ملف المحكوم بنجاح');

        } catch (e) {
            console.error('PDF Export Error:', e);
            hideLoadingIndicator();
            showErrorMessage('خطأ أثناء تصدير PDF: ' + e.message);
        }
    }

    /**
     * Get convict name from page
     */
    function getConvictName() {
        const nameElement = document.querySelector('.detail-value');
        if (nameElement && nameElement.textContent) {
            return nameElement.textContent.trim().replace(/\s+/g, '_');
        }
        return 'محكوم';
    }

    /**
     * Wait for a delay
     */
    function delay(ms) {
        return new Promise(resolve => setTimeout(resolve, ms));
    }

    /**
     * Wait for all images to load
     */
    function waitForImagesToLoad(container) {
        const imgs = container.getElementsByTagName('img');
        const promises = [];
        for (let img of imgs) {
            if (!img.complete) {
                promises.push(new Promise(resolve => {
                    img.onload = resolve;
                    img.onerror = resolve;
                }));
            }
        }
        return Promise.all(promises);
    }

    /**
     * Ensure required libraries are loaded
     */
    async function ensureLibrariesLoaded() {
        if (!window.jspdf) {
            await loadScript('https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js');
        }
        if (!window.html2canvas) {
            await loadScript('https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js');
        }
    }

    /**
     * Dynamically load a script
     */
    function loadScript(src) {
        return new Promise((resolve, reject) => {
            const script = document.createElement('script');
            script.src = src;
            script.onload = resolve;
            script.onerror = () => reject(new Error('فشل تحميل ' + src));
            document.head.appendChild(script);
        });
    }

    /**
     * Show loading indicator
     */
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
            <div style="background: white; padding: 40px; border-radius: 15px; text-align: center; min-width: 300px; box-shadow: 0 10px 40px rgba(0,0,0,0.3);">
                <div style="width: 60px; height: 60px; border: 6px solid #f3f3f3; border-top: 6px solid #81715e; border-radius: 50%; margin: 0 auto 20px; animation: spin 1s linear infinite;"></div>
                <p style="color: #81715e; font-size: 20px; font-weight: bold; margin: 0;">جاري تصدير ملف المحكوم...</p>
                <p style="color: #666; font-size: 14px; margin: 10px 0 0 0;">يرجى الانتظار</p>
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

    /**
     * Hide loading indicator
     */
    function hideLoadingIndicator() {
        const loader = document.getElementById('pdfLoader');
        if (loader) {
            loader.remove();
        }
    }

    /**
     * Show success message
     */
    function showSuccessMessage(msg) {
        const successBox = document.createElement('div');
        successBox.style.cssText = `
            position: fixed;
            top: 100px;
            right: 20px;
            background: linear-gradient(135deg, #d4edda 0%, #c3e6cb 100%);
            color: #155724;
            padding: 15px 25px;
            border-radius: 8px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
            z-index: 10000;
            direction: rtl;
            text-align: right;
            min-width: 250px;
            animation: slideInRight 0.4s ease-out;
            font-family: Arial, sans-serif;
        `;

        successBox.innerHTML = `
            <div style="display: flex; align-items: center; gap: 12px;">
                <div style="width: 24px; height: 24px; background: #28a745; border-radius: 50%; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="3" stroke-linecap="round" stroke-linejoin="round">
                        <polyline points="20 6 9 17 4 12"></polyline>
                    </svg>
                </div>
                <div>
                    <div style="font-size: 16px; font-weight: bold; color: #155724; margin-bottom: 2px;">نجاح!</div>
                    <div style="font-size: 14px; color: #155724;">${msg}</div>
                </div>
            </div>
            <style>
                @keyframes slideInRight {
                    from {
                        opacity: 0;
                        transform: translateX(100px);
                    }
                    to {
                        opacity: 1;
                        transform: translateX(0);
                    }
                }
                @keyframes slideOutRight {
                    from {
                        opacity: 1;
                        transform: translateX(0);
                    }
                    to {
                        opacity: 0;
                        transform: translateX(100px);
                    }
                }
            </style>
        `;

        document.body.appendChild(successBox);

        setTimeout(() => {
            successBox.style.animation = 'slideOutRight 0.4s ease-out';
            setTimeout(() => {
                successBox.remove();
            }, 400);
        }, 3000);
    }

    /**
     * Show error message
     */
    function showErrorMessage(msg) {
        const errorBox = document.createElement('div');
        errorBox.style.cssText = `
            position: fixed;
            top: 100px;
            right: 20px;
            background: linear-gradient(135deg, #f8d7da 0%, #f5c6cb 100%);
            color: #721c24;
            padding: 15px 25px;
            border-radius: 8px;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
            z-index: 10000;
            direction: rtl;
            text-align: right;
            min-width: 250px;
            animation: slideInRight 0.4s ease-out;
            font-family: Arial, sans-serif;
        `;

        errorBox.innerHTML = `
            <div style="display: flex; align-items: center; gap: 12px;">
                <div style="width: 24px; height: 24px; background: #dc3545; border-radius: 50%; display: flex; align-items: center; justify-content: center; flex-shrink: 0;">
                    <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="white" stroke-width="3" stroke-linecap="round" stroke-linejoin="round">
                        <line x1="18" y1="6" x2="6" y2="18"></line>
                        <line x1="6" y1="6" x2="18" y2="18"></line>
                    </svg>
                </div>
                <div>
                    <div style="font-size: 16px; font-weight: bold; color: #721c24; margin-bottom: 2px;">خطأ!</div>
                    <div style="font-size: 14px; color: #721c24;">${msg}</div>
                </div>
            </div>
        `;

        document.body.appendChild(errorBox);

        setTimeout(() => {
            errorBox.style.animation = 'slideOutRight 0.4s ease-out';
            setTimeout(() => {
                errorBox.remove();
            }, 400);
        }, 4000);
    }

    // Export functions to global scope
    window.exportConvictFilePDF = exportConvictFilePDF;
    window.exportToPDF = exportConvictFilePDF;

    console.log('ConvictFile PDF Export module loaded successfully ✓');
})();