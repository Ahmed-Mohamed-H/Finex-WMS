import http from 'k6/http';
import { check } from 'k6';

const BASE_URL = 'https://localhost:7046/api/catalog/products';

export const options = {
  vus: 150,
  duration: '20s',
  insecureSkipTLSVerify: true,
};

export function setup() {
  const createdIds = [];
  const seedCount = 50;

  for (let i = 0; i < seedCount; i++) {
    const tag = `GET-SEED-${Date.now()}-${i}-${Math.floor(Math.random() * 100000)}`;
    const payload = JSON.stringify({
      sku: tag,
      name: `Seed Product ${tag}`,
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
      timeout: '5s',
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
    throw new Error('لم يتم إنشاء أي منتجات تجريبية في setup؛ تأكد أن الـ API شغال و categoryId=1 موجود.');
  }

  return { ids: createdIds };
}

export default function (data) {
  const randomIndex = Math.floor(Math.random() * data.ids.length);
  const id = data.ids[randomIndex];

  const res = http.get(`${BASE_URL}/${id}`, {
    timeout: '5s',
  });

  check(res, {
    'status is 200': (r) => r.status === 200,
  });
}
