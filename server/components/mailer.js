const API_KULCS = process.env.RESEND_API_KEY;
const FELADO = process.env.MAIL_FROM || 'Oktatási Pénzügykezelő <noreply@oktatasipenzugykezelo.hu>';

export function levelSablon(cim, tartalom) {
    return `
        <div style="background:#f3f5f9; padding:24px; font-family:Segoe UI, Arial, sans-serif; color:#1f2937;">
        <div style="max-width:560px; margin:0 auto; background:#ffffff; border-radius:10px; overflow:hidden;">
            <div style="background:#3d6fe0; color:#ffffff; padding:18px 24px; font-size:18px; font-weight:bold;">Oktatási Pénzügykezelő</div>
            <div style="padding:24px;">
            <h2 style="margin:0 0 16px; font-size:20px;">${cim}</h2>
            ${tartalom}
            </div>
            <div style="padding:14px 24px; background:#f9fafb; color:#6b7280; font-size:12px;">Ezt a levelet a rendszer automatikusan küldte, kérjük, ne válaszolj rá.</div>
        </div>
        </div>`;
    }

export async function emailKuldes(cimzett, targy, html) {
    if (!API_KULCS) {
        console.log('--- E-MAIL (nem lett elküldve, nincs RESEND_API_KEY) ---');
        console.log('Címzett:', cimzett);
        console.log('Tárgy:  ', targy);
        console.log(html);
        console.log('--------------------------------------------------');
        return;
    }

    const valasz = await fetch('https://api.resend.com/emails', {
        method: 'POST',
        headers: {
            'Authorization': `Bearer ${API_KULCS}`,
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({from: FELADO, to: [cimzett], subject: targy, html: html})
    });

    if (!valasz.ok) {
        const hiba = await valasz.text();
        throw new Error(`E-mail küldési hiba (${valasz.status}): ${hiba}`);
    }
}