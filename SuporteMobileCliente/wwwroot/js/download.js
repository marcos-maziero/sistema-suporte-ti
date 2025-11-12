// Função para download de arquivos (PDF/Excel)
window.downloadFile = function(fileName, mimeType, base64) {
    try {
        console.log('downloadFile chamado:', fileName);
        
        const byteCharacters = atob(base64);
        const byteNumbers = new Array(byteCharacters.length);
        for (let i = 0; i < byteCharacters.length; i++) {
            byteNumbers[i] = byteCharacters.charCodeAt(i);
        }
        const byteArray = new Uint8Array(byteNumbers);
        const blob = new Blob([byteArray], { type: mimeType });
        
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = fileName;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        window.URL.revokeObjectURL(url);
        
        console.log('Download concluído:', fileName);
        return true;
    } catch (error) {
        console.error('Erro no download:', error);
        alert('❌ Erro ao fazer download: ' + error.message);
        return false;
    }
};

console.log('✅ download.js carregado - downloadFile disponível!');
