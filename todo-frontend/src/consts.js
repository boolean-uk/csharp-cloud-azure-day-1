import "react";

// const url = import.meta.env.VITE_ENDPOINT_URL; //|| "http://localhost:5168";
const url = "https://jonnaappservicestuff-fsdub6ckdpg4fyeg.northeurope-01.azurewebsites.net/";
// ensure trailing / is removed
export const API_URL = url.replace(/\/$/, "");
