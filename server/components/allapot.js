export function ujStatusz(o, kedvezmeny) {
    if (o.due_amount === 0) {
        return 'open';
    }
    if (o.with_teacher > 0) {
        return 'with_teacher';
    }
    if (o.paid_amount >= o.due_amount - kedvezmeny) {
        return 'paid';
    }
    if (o.paid_amount > 0) {
        return 'partial';
    }
    return 'open';
}
