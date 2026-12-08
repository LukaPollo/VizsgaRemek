export function csakAdmin(req, res, next) {
    if (req.user.role !== 'admin') {
        return res.status(403).json({ error: 'Ehhez nincs jogosultságod.' });
    }
    next();
}