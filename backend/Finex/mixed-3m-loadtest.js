import http from 'k6/http';
import { check } from 'k6';

const BASE_URL = 'https://localhost:7046/api/catalog/products';

export const options = {
  vus: 200,
  duration: '3m',
  insecureSkipTLSVerify: true,
};

export function setup() {
  const createdIds = [];
  const seedCount = 50;

  for (let i = 0; i < seedCount; i++) {
    const tag = `MIX-SEED-${Date.now()}-${i}-${Math.floor(Math.random() * 100000)}`;
    const payload = JSON.stringify({
      sku: tag,
      name: `Mix Seed Product ${tag}`,
      categoryId: 1,
      storageZone: 1,
      trackingMode: 1,
      status: 1,
      physicalProperties: {
        widthCm: 10,
        heightCm: 10,
        lengthCm: 10,
        storageZone: 1,
        packCapacity: 1,
        packagingType: 1,
        netWeightGrams: 500,
        grossWeightGrams: 550,
      },
    });

    const res = http.post(BASE_URL, payload, {
      headers: { 'Content-Type': 'application/json' },
      timeout: '10s',
    });

    if (res.status === 200 || res.status === 201) {
      const body = res.json();
      const id = body?.data?.id ?? body?.id;
      if (id) {
        createdIds.push(id);
      }
    }
  }

  if (createdIds.length === 0) {
    throw new Error('لم يتم إنشاء منتجات البداية في setup؛ تأكد أن الـ API شغال وأن categoryId=1 موجود.');
  }

  return { ids: createdIds };
}

export default function (data) {
  const roll = Math.random();

  if (roll < 0.7) {
    // 70%: GET by ID
    const id = data.ids[Math.floor(Math.random() * data.ids.length)];
    const res = http.get(`${BASE_URL}/${id}`, { timeout: '10s' });
    check(res, { 'GET by id is 200': (r) => r.status === 200 });
  } else if (roll < 0.9) {
    // 20%: GET list with pagination
    const page = Math.floor(Math.random() * 3) + 1;
    const res = http.get(`${BASE_URL}?page=${page}&pageSize=20`, { timeout: '10s' });
    check(res, { 'GET list is 200': (r) => r.status === 200 });
  } else {
    // 10%: POST new product
    const uniqueId = `${__VU}-${__ITER}-${Date.now()}-${Math.floor(Math.random() * 100000)}`;
    const payload = JSON.stringify({
      sku: `MIX-POST-${uniqueId}`,
      name: `Mix Post Product ${uniqueId}`,
      categoryId: 1,
      storageZone: 1,
      trackingMode: 1,
      status: 1,
      physicalProperties: {
        widthCm: 10,
        heightCm: 10,
        lengthCm: 10,
        storageZone: 1,
        packCapacity: 1,
        packagingType: 1,
        netWeightGrams: 500,
        grossWeightGrams: 550,
      },
    });

    const res = http.post(BASE_URL, payload, {
      headers: { 'Content-Type': 'application/json' },
      timeout: '10s',
    });

    check(res, { 'POST is 200 or 201': (r) => r.status === 200 || r.status === 201 });
  }
}
