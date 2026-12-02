import http from 'k6/http';
import { check } from 'k6';

export const options = {
  vus: 50,
  duration: '15s',
  insecureSkipTLSVerify: true,
};

export default function () {
  const uniqueId = `${__VU}-${__ITER}-${Date.now()}-${Math.floor(Math.random() * 100000)}`;

  const payload = JSON.stringify({
    sku: `LOAD-TEST-SKU-${uniqueId}`,
    name: `Load Test Product ${uniqueId}`,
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

  const params = {
    headers: {
      'Content-Type': 'application/json',
    },
    timeout: '5s',
  };

  const res = http.post('https://localhost:7046/api/catalog/products', payload, params);

  check(res, {
    'status is 200 or 201': (r) => r.status === 200 || r.status === 201,
  });
}
