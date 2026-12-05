import mysql from 'mysql2/promise';
import 'dotenv/config';

if (!process.env.DB_URL) {
    throw new Error('Hiányzik a DB_URL környezeti változó');
}

const pool = mysql.createPool({
    uri: process.env.DB_URL,
    database: process.env.DB_NAME || 'oktatasi_penzugykezelo',
    allowPublicKeyRetrieval: true,
    waitForConnections: true,
    connectionLimit: 10
});

export default pool;