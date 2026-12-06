const likedSrc = "/assets/icons/like-filled.png";
const unlikedSrc = "/assets/icons/like.png";

function onToggleLikePost(elemId, id) {
    const elem = document.getElementById(elemId);
    // lajknuto
    if (elem.value === "true") {
        fetch(url(`/api/posts/unlike/${id}`, {method: "post"}))
        elem.getElementsByTagName("img")[0].src = unlikedSrc;
        elem.value = "false"
    } 
    else {
        fetch(url(`/api/posts/like/${id}`, {method: "post"}))
        elem.getElementsByTagName("img")[0].src = likedSrc;
        elem.value = "true"
    }
}

function onToggleLikeComment(elemId, id) {
    const elem = document.getElementById(elemId);
    // lajknuto
    if (elem.value === "true") {
        fetch(url(`/api/comments/unlike/${id}`, {method: "post"}))
        elem.getElementsByTagName("img")[0].src = unlikedSrc;
        elem.value = "false"
    }
    else {
        fetch(url(`/api/comments/like/${id}`, {method: "post"}))
        elem.getElementsByTagName("img")[0].src = likedSrc;
        elem.value = "true"
    }
}

function postAndRefresh(url) {
    fetch(url, {method: "post"}).then(() => {
        window.location.reload();
    })
}

function onToggleFollow(followingId, buttonId) {
    const elem = document.getElementById(buttonId);
    if (elem.value === "true") {
        postAndRefresh(url(`api/users/unfollow/${followingId}`))
    }
    else {
        postAndRefresh(url(`api/users/follow/${followingId}`))
    }
}

function url(path) {
    return `${window.apiBaseUrl}${path}`;
}