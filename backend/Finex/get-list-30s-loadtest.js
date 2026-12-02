import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5169';
const CATEGORY_ID = Number(__ENV.CATEGORY_ID || 6);

export const options = {
  scenarios: {
    get_list_30s_mixed: {
      executor: 'constant-vus',
      vus: 20,
      duration: '30s',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    'http_req_duration{kind:get}': ['p(95)<500', 'p(99)<1000'],
    'http_req_duration{kind:post}': ['p(95)<1000', 'p(99)<2000'],
  },
};

export default function () {
  const iter = __ITER;
  const isPost = iter % 5 === 0;

  if (isPost) {
    const suffix = `${__VU}-${iter}-${Date.now()}`;
    const payload = JSON.stringify({
      sku: `SKU-30S-${suffix}`,
      name: `Tissue Roll 30S ${suffix}`,
      description: null,
      categoryId: CATEGORY_ID,
      trackingMode: 1,
      shelfLifeDays: 365,
      maxStackLayers: null,
      minStockLevel: null,
      activateImmediately: true,
      physicalProperties: {
        grossWeightGrams: 500,
        netWeightGrams: 450,
        lengthCm: 20,
        widthCm: 15,
        heightCm: 12,
        packagingType: 1,
        packCapacity: 24,
        storageZone: 1,
      },
      technicalSpecs: {
        plyCount: 2,
        baseWeightGsm: 16,
        individualPackType: 'Pull-Out Carton Box',
        color: 'White',
      },
    });

    const res = http.post(`${BASE_URL}/api/catalog/products`, payload, {
      headers: { 'Content-Type': 'application/json' },
      tags: { kind: 'post' },
    });

    check(res, {
      'POST status is 200 or 201': (r) => r.status === 200 || r.status === 201,
    });
  } else {
    const page = (iter % 10) + 1;
    const res = http.get(`${BASE_URL}/api/catalog/products?page=${page}&pageSize=20`, {
      tags: { kind: 'get' },
    });

    check(res, {
      'GET status is 200': (r) => r.status === 200,
    });
  }

  sleep(0.1);
}
