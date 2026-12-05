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