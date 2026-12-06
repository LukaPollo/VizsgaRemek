import 'dotenv/config';
import express from 'express';
import cors from 'cors';

import health from '../routes/health.js'
import institutions from '../routes/institutions.js'
import registrationsRouter from '../routes/registrations.js';
import authRouter from '../components/auth.js';

const app = express();
app.set('trust proxy', 1);

app.use(cors({
    origin: ['https://www.oktatasipenzugykezelo.hu', 'https://oktatasipenzugykezelo.hu', 'http://localhost:5173']
}));
app.use(express.json());
app.use(express.urlencoded({ extended: false }));

const API = '/api/v1';

app.use(API + '/health', health);
app.use(API + '/institutions', institutions);
app.use(API + '/registrations', registrationsRouter);
app.use(API + '/auth', authRouter);

const port = process.env.PORT || 3000;
app.listen(port, () => {
    console.log(`A szerver elindult a ${port} porton`);
});