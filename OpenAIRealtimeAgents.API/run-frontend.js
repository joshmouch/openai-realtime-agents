const { spawn } = require('child_process');
const path = require('path');

const frontendPath = path.join(__dirname, '..');

// Install dependencies if needed
const install = spawn('npm', ['install'], { cwd: frontendPath });

install.on('close', (code) => {
    if (code !== 0) {
        console.error('Failed to install dependencies');
        return;
    }

    // Build and run Next.js app
    const nextDev = spawn('npm', ['run', 'dev'], { 
        cwd: frontendPath,
        stdio: 'inherit'
    });

    nextDev.on('error', (err) => {
        console.error('Failed to start Next.js:', err);
    });
});

install.stdout?.pipe(process.stdout);
install.stderr?.pipe(process.stderr);
