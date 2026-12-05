const API_KULCS = process.env.RESEND_API_KEY;
const FELADO = process.env.MAIL_FROM || 'Oktatási Pénzügykezelő <noreply@oktatasipenzugykezelo.hu>';


export async function emailkuldes(cimzett, targy, html) {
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