import "react";

const url = "http://localhost:5168"; //|| ; import.meta.env.VITE_ENDPOINT_URL;

// ensure trailing / is removed
export const API_URL = url.replace(/\/$/, "");
