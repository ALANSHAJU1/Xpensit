// import axios from 'axios';

// const API = 'http://localhost:5206/api';

// export const api = axios.create({
//   baseURL: API
// });

// // Attach JWT automatically
// api.interceptors.request.use(config => {
//   const token = localStorage.getItem('token');
//   if (token) {
//     config.headers.Authorization = `Bearer ${token}`;
//   }
//   return config;
// });


import axios from 'axios';

const API = 'http://localhost:5206/api';

export const api = axios.create({
  baseURL: API
});


// Attach JWT automatically

api.interceptors.request.use(config => {

  const token = localStorage.getItem('token');

  if (token) {

    config.headers.Authorization =
      `Bearer ${token}`;
  }

  return config;
});


// =========================
// AI CHAT API
// =========================

export const sendChatMessage = async (
  userId: number,
  message: string
) => {

  const response = await api.post(
    '/chat',
    {
      userId,
      message
    }
  );

  return response.data;
};