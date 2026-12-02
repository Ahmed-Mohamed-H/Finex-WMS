import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5169';
const CATEGORY_ID = Number(__ENV.CATEGORY_ID || 6);
const VUS = Number(__ENV.VUS || 100);

const ALLOWED_PACK_TYPES = [
  'Pull-Out Carton Box',
  'Flexible Nylon Pack',
  'Pocket Pack',
  'Individual Wrapped Roll',
  'Bulk Shrink Pack',
];

const ALLOWED_COLORS = [
  'White',
  'Off-White',
  'Natural Kraft',
  'Printed / Colored',
];

const createdIds = [];

export const options = {
  scenarios: {
    burn_5m_mixed: {
      executor: 'ramping-vus',
      startVUs: 20,
      stages: [
        { duration: '30s', target: VUS },
        { duration: '4m', target: VUS },
        { duration: '30s', target: 0 },
      ],
      gracefulRampDown: '10s',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.05'],
    'http_req_duration{kind:get_list}': ['p(95)<800', 'p(99)<1500'],
    'http_req_duration{kind:get_by_id}': ['p(95)<800', 'p(99)<1500'],
    'http_req_duration{kind:post_create}': ['p(95)<1500', 'p(99)<3000'],
  },
};

function buildProductPayload(suffix, categoryId = CATEGORY_ID) {
  const chosenPack = ALLOWED_PACK_TYPES[Math.abs(suffix.length) % ALLOWED_PACK_TYPES.length];
  const chosenColor = ALLOWED_COLORS[Math.abs(suffix.charCodeAt(suffix.length - 1)) % ALLOWED_COLORS.length];

  return JSON.stringify({
    sku: `SKU-BURN5M-${suffix}`,
    name: `Burn Tissue ${suffix}`,
    description: '5-minute burn stress test payload',
    categoryId,
    trackingMode: 1,
    shelfLifeDays: 365,
    maxStackLayers: 8,
    minStockLevel: 50,
    activateImmediately: true,
    physicalProperties: {
      grossWeightGrams: 520,
      netWeightGrams: 460,
      lengthCm: 22,
      widthCm: 16,
      heightCm: 12,
      packagingType: 1,
      packCapacity: 24,
      storageZone: 1,
    },
    technicalSpecs: {
      plyCount: 2,
      baseWeightGsm: 16,
      individualPackType: chosenPack,
      color: chosenColor,
    },
  });
}

export default function () {
  const iter = __ITER;
  const vu = __VU;
  const suffix = `${vu}-${iter}-${Date.now()}-${Math.floor(Math.random() * 10000)}`;
  const bucket = iter % 10;

  if (bucket === 0 || bucket === 5) {
    const res = http.post(
      `${BASE_URL}/api/catalog/products`,
      buildProductPayload(suffix),
      {
        headers: { 'Content-Type': 'application/json' },
        tags: { kind: 'post_create' },
      }
    );

    const ok = check(res, {
      'POST create 200 or 201': (r) => r.status === 200 || r.status === 201,
    });

    if (ok && createdIds.length < 3000) {
      try {
        const body = res.json();
        const id = body?.data?.id ?? body?.id;
        if (id) {
          createdIds.push(id);
        }
      } catch (_) {}
    }
  } else if (bucket === 6 && createdIds.length > 0) {
    const id = createdIds[Math.floor(Math.random() * createdIds.length)];
    const res = http.get(`${BASE_URL}/api/catalog/products/${id}`, {
      tags: { kind: 'get_by_id' },
    });

    check(res, {
      'GET by id 200 or 404': (r) => r.status === 200 || r.status === 404,
    });
  } else if (bucket === 9) {
    const badPayload = buildProductPayload(suffix, 999999);
    const res = http.post(`${BASE_URL}/api/catalog/products`, badPayload, {
      headers: { 'Content-Type': 'application/json' },
      tags: { kind: 'post_invalid' },
    });

    check(res, {
      'POST invalid returns 400 or 404': (r) => r.status === 400 || r.status === 404,
    });
  } else {
    const page = (iter % 20) + 1;
    const pageSize = iter % 2 === 0 ? 20 : 50;
    const res = http.get(`${BASE_URL}/api/catalog/products?page=${page}&pageSize=${pageSize}`, {
      tags: { kind: 'get_list' },
    });

    check(res, {
      'GET list 200': (r) => r.status === 200,
    });
  }

  sleep(0.01);
}
