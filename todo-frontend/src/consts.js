import "react";

//const url = import.meta.env.VITE_ENDPOINT_URL || "http://localhost:5168";
const url = "https://timstodo-cae9emgfbndua4fm.northeurope-01.azurewebsites.net/";

// ensure trailing / is removed
export const API_URL = url.replace(/\/$/, "");
