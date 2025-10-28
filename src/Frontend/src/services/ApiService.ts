import axios from 'axios';

const ApiService = axios.create({
  baseURL: import.meta.env.BACKEND_URL || "http://localhost:8080/api",
});

export default ApiService;
