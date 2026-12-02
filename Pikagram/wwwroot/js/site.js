const likedSrc = "/assets/icons/like-filled.png";
const unlikedSrc = "/assets/icons/like.png";

function apiUrl(path) {
    return `${window.apiUrl}/${path}`
}

function onToggleLikePost(elemId, id) {
    const elem = document.getElementById(elemId);
    // lajknuto
    if (elem.value === "true") {
        fetch(apiUrl(`api/posts/${id}/unlike`), {method: "post"})
        elem.getElementsByTagName("img")[0].src = unlikedSrc;
        elem.value = "false"
    } 
    else {
        fetch(apiUrl(`api/posts/${id}/like`), {method: "post"})
        elem.getElementsByTagName("img")[0].src = likedSrc;
        elem.value = "true"
    }
}

function onToggleLikeComment(elemId, id) {
    const elem = document.getElementById(elemId);
    // lajknuto
    if (elem.value === "true") {
        fetch(apiUrl(`api/comments/${id}/unlike`), {method: "post"})
        elem.getElementsByTagName("img")[0].src = unlikedSrc;
        elem.value = "false"
    }
    else {
        fetch(apiUrl(`api/comments/${id}/like`), {method: "post"})
        elem.getElementsByTagName("img")[0].src = likedSrc;
        elem.value = "true"
    }
}

function postAndRefresh(url) {
    fetch(apiUrl(url), {method: "post"}).then(() => {
        window.location.reload();
    })
}

function onToggleFollow(followingId, buttonId) {
    const elem = document.getElementById(buttonId);
    if (elem.value === "true") {
        postAndRefresh(apiUrl(`api/users/${followingId}/unfollow`))
    }
    else {
        postAndRefresh(apiUrl(`/api/users/${followingId}/follow`))
    }
}