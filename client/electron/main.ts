import { app, BrowserWindow, ipcMain } from 'electron';
import path from 'path';
import { spawn, ChildProcess } from 'child_process';
import fs from 'fs';

let mainWindow: BrowserWindow | null = null;
let apiProcess: ChildProcess | null = null;

function startBackend() {
    const isDev = process.env.VITE_DEV_SERVER_URL;
    const projectPath = path.join(process.cwd(), '../server/MortgAI.API');

    if (isDev) {
        // In dev, we assume the user might run it separately, or we try to run it
        apiProcess = spawn('dotnet', ['run', '--project', projectPath, '--urls', 'http://localhost:5000'], {
            shell: true,
            stdio: 'inherit'
        });
    } else {
        // In production, the API binary would be bundled
        const apiBinary = path.join(process.resourcesPath, 'api', 'MortgAI.API.exe');
        if (fs.existsSync(apiBinary)) {
            apiProcess = spawn(apiBinary, ['--urls', 'http://localhost:5000'], { stdio: 'inherit' });
        }
    }

    apiProcess?.on('error', (err) => console.error('Failed to start backend:', err));
}

function createWindow() {
    mainWindow = new BrowserWindow({
        width: 1200,
        height: 800,
        webPreferences: {
            preload: path.join(__dirname, 'preload.js'),
            nodeIntegration: false,
            contextIsolation: true,
        },
        title: 'MortgAI Indexer™',
        backgroundColor: '#0f172a', // Slate-900
    });

    if (process.env.VITE_DEV_SERVER_URL) {
        mainWindow.loadURL(process.env.VITE_DEV_SERVER_URL);
        mainWindow.webContents.openDevTools();
    } else {
        mainWindow.loadFile(path.join(__dirname, '../dist/index.html'));
    }

    mainWindow.on('closed', () => {
        mainWindow = null;
    });
}

app.whenReady().then(() => {
    startBackend();
    createWindow();
});

app.on('window-all-closed', () => {
    if (apiProcess) apiProcess.kill();
    if (process.platform !== 'darwin') {
        app.quit();
    }
});

app.on('activate', () => {
    if (mainWindow === null) {
        createWindow();
    }
});

app.on('quit', () => {
    if (apiProcess) apiProcess.kill();
});
