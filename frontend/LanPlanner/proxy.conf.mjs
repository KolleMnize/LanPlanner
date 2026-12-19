// frontend/LanPlanner/proxy.conf.mjs
const token = process.env.LANPLANNER_DEV_TOKEN;

if (!token) {
  console.warn('LANPLANNER_DEV_TOKEN ist nicht gesetzt, die API wird 401 liefern.');
}

export default {
  '/api': {
    target: 'http://localhost:5275',
    secure: false,
    changeOrigin: true,
    ws: true,
    headers: token ? { 'Cf-Access-Jwt-Assertion': token } : {},
  },
};
