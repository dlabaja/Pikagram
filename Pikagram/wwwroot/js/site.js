const likedSrc = "/assets/icons/like-filled.png";
const unlikedSrc = "/assets/icons/like.png";

function onToggleLikePost(elemId, id, userId) {
    const elem = document.getElementById(elemId);
    // lajknuto
    if (elem.value === "true") {
        post(`api/posts/${id}/unlike`, {userId: userId})
        elem.getElementsByTagName("img")[0].src = unlikedSrc;
        elem.value = "false"
    }
    else {
        post(`api/posts/${id}/like`, {userId: userId})
        elem.getElementsByTagName("img")[0].src = likedSrc;
        elem.value = "true"
    }
}

function onToggleLikeComment(elemId, id, userId) {
    const elem = document.getElementById(elemId);
    // lajknuto
    if (elem.value === "true") {
        post(`api/comments/${id}/unlike`, {userId: userId})
        elem.getElementsByTagName("img")[0].src = unlikedSrc;
        elem.value = "false"
    }
    else {
        post(`api/comments/${id}/like`, {userId: userId})
        elem.getElementsByTagName("img")[0].src = likedSrc;
        elem.value = "true"
    }
}

function postAndRefresh(path, body, method="post") {
    post(path, body, method).then(() => {
        window.location.reload();
    })
}

async function post(path, body, method="post") {
    await fetch(url(path), {
        method: method,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    })
}

function onToggleFollow(followingId, buttonId, userId) {
    const elem = document.getElementById(buttonId);
    if (elem.value === "true") {
        postAndRefresh(`api/user/${followingId}/unfollow`, {userId: userId})
    }
    else {
        postAndRefresh(`api/user/${followingId}/follow`, {userId: userId})
    }
}

function deleteComment(commentId, userId) {
    postAndRefresh(`api/comments/${commentId}/delete/`, {userId: userId}, "delete");
}

function url(path) {
    return `${window.apiBaseUrl}${path}`;
}