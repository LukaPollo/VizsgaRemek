import 'dotenv/config';
import express from 'express';
import cors from 'cors';

import health from '../routes/health.js'
import institutions from '../routes/institutions.js'
import registrationsRouter from '../routes/registrations.js';
import authRouter from '../components/auth.js';
import classesRouter from '../routes/classes.js';
import studentsRouter from '../routes/students.js';
import teachers from '../routes/teachers.js';
import schoolYears from '../routes/schoolYears.js';
import requests from '../routes/requests.js';
import obligations from '../routes/obligations.js';
import products from '../routes/products.js';
import cashdesk from '../routes/cashdesk.js';
import dashboard from '../routes/dashboard.js';

const app = express();
app.set('trust proxy', 1);

app.use(cors({
    origin: ['https://www.oktatasipenzugykezelo.hu', 'https://oktatasipenzugykezelo.hu', 'http://localhost:5173', 'https://oktatasi-penzugykezelo-webapp.vercel.app']
}));
app.use(express.json());
app.use(express.urlencoded({ extended: false }));

const API = '/api/v1';

app.use(API + '/health', health);
app.use(API + '/institutions', institutions);
app.use(API + '/registrations', registrationsRouter);
app.use(API + '/auth', authRouter);
app.use(API + '/classes', classesRouter);
app.use(API + '/students', studentsRouter);
app.use(API + '/teachers', teachers);
app.use(API + '/school-years', schoolYears);
app.use(API + '/requests', requests);
app.use(API + '/obligations', obligations);
app.use(API + '/products', products);
app.use(API + '/cashdesk', cashdesk);
app.use(API + '/dashboard', dashboard);

const port = process.env.PORT || 3000;
app.listen(port, () => {
    console.log(`A szerver elindult a ${port} porton`);
});