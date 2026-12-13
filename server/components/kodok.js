import crypto from 'node:crypto'

export function hash(szoveg) {
    return crypto.createHash('sha256').update(szoveg).digest('hex');
};

export function linkToken() {
    return crypto.randomBytes(32).toString('hex');
};

export function registerCode() {
    return String(crypto.randomInt(0, 1000000)).padStart(6, (0));
};

export function diakKod() {
    const betuk = 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789';
    let kod = '';
    for (let i = 0; i < 8; i++) {
        kod += betuk[crypto.randomInt(0, betuk.length)];
    }
    return kod;
};

export function qrToken() {
    return crypto.randomBytes(16).toString('hex');
};