import jwt from 'jsonwebtoken';

export function bejelentkezve(req, res, next) {
    const fejlec = req.headers.authorization;

    if (!fejlec || !fejlec.startsWith('Bearer ')) {
        return res.status(401).json({ error: 'Ehhez be kell jelentkezni.' });
    }

    const token = fejlec.substring(7);

    try {
        req.user = jwt.verify(token, process.env.JWT_SECRET);
        next();
    } catch (err) {
        return res.status(401).json({ error: 'A munkamenet lejárt. Jelentkezz be újra.' });
    }
}