const http = require('http');
const fs = require('fs');
const path = require('path');

const hostname = '127.0.0.1';
const port = 3000;
const CHUNK_SIZE = 1000000;

const mimeTypes = {
    '.html': 'text/html',
    '.css': 'text/css',
    '.js': 'text/javascript',
    '.jpg': 'image/jpeg',
    '.mp4': 'video/mp4'
};

function requestHandler(req, res) {
    if (req.url === '/') {
        const htmlPath = path.join(__dirname, 'index.html');
        res.writeHead(200, { 'Content-Type': 'text/html' });
        fs.createReadStream(htmlPath).pipe(res);

    } else if (req.url === '/video') {
        const range = req.headers.range;
        if (!range) {
            res.writeHead(400, { 'Content-Type': 'text/plain' });
            return res.end('Header Range mancante');
        }

        const videoPath = path.join(__dirname, '/video/spiderMira.mp4');

        let videoSize;
        try {
            videoSize = fs.statSync(videoPath).size;
        } catch (err) {
            res.writeHead(404, { 'Content-Type': 'text/plain' });
            return res.end('File video non trovato sul server');
        }

        // Sostituisci il calcolo di start ed end con questo:
        const parts = range.replace(/bytes=/, "").split("-");
        const start = parseInt(parts[0], 10);
        const end = parts[1] 
            ? parseInt(parts[1], 10) 
            : Math.min(start + CHUNK_SIZE, videoSize - 1);

        const contentLength = end - start + 1;

        res.writeHead(206, {
            'Content-Range': `bytes ${start}-${end}/${videoSize}`,
            'Accept-Ranges': 'bytes',
            'Content-Length': contentLength,
            'Content-Type': 'video/mp4'
        });

        const readStream = fs.createReadStream(videoPath, { start, end });
        readStream.pipe(res);

        readStream.on('error', () => {
            if (!res.headersSent) {
                res.writeHead(500, { 'Content-Type': 'text/plain' });
            }
            res.end();
        });

    } else if (req.url.endsWith('.css')) {
        const cssPath = path.join(__dirname, req.url);
        const ext = path.extname(cssPath).toLowerCase();
        const contentType = mimeTypes[ext] || 'text/css';

        const cssStream = fs.createReadStream(cssPath);
        cssStream.on('open', () => {
            res.writeHead(200, { 'Content-Type': contentType });
            cssStream.pipe(res);
        });
        cssStream.on('error', () => {
            res.writeHead(404, { 'Content-Type': 'text/plain' });
            res.end('CSS non trovato');
        });

    } else {
        const errorStream = fs.createReadStream(path.join(__dirname, 'error.html'));
        errorStream.on('open', () => {
            res.writeHead(404, { 'Content-Type': 'text/html' });
            errorStream.pipe(res);
        });
        errorStream.on('error', () => {
            res.writeHead(404, { 'Content-Type': 'text/plain' });
            res.end('404 - Pagina non trovata');
        });
    }
}

const server = http.createServer(requestHandler);

server.listen(port, hostname, () => {
    console.log(`Server attivo su http://${hostname}:${port}/`);
});