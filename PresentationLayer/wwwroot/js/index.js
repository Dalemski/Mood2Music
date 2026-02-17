document.addEventListener("DOMContentLoaded", function () {
   const container = document.getElementById("like-dislike-container");
   if (!container) return;

   const likeUrl = container.getAttribute("data-like-url");
   const dislikeUrl = container.getAttribute("data-dislike-url");
   const songName = container.getAttribute("data-song-name");

   const csrfTokenInput = document.querySelector(
      'input[name="__RequestVerificationToken"]'
   );
   if (!csrfTokenInput) return;
   const csrfToken = csrfTokenInput.value;

   const likeButton = document.getElementById("like-button");
   const dislikeButton = document.getElementById("dislike-button");
   const likeCountSpan = document.getElementById("like-count");

   function getVote(songName) {
      const data = localStorage.getItem(`vote_${songName}`);
      return data ? JSON.parse(data) : { action: null, toggles: 0 };
   }

   function setVote(songName, action, toggles) {
      localStorage.setItem(
         `vote_${songName}`,
         JSON.stringify({ action, toggles })
      );
   }

   function handleVote(url, actionType, oppositeType) {
      const vote = getVote(songName);

      if (vote.toggles >= 2) {
         alert("You have already changed your vote twice for this song.");
         return;
      }

      if (vote.action === actionType) {
         alert(
            `You have already ${
               actionType === "like" ? "liked" : "disliked"
            } this song.`
         );
         return;
      }

      fetch(url, {
         method: "POST",
         headers: {
            "Content-Type": "application/json",
            RequestVerificationToken: csrfToken,
         },
      })
         .then((response) => {
            if (!response.ok)
               throw new Error(`HTTP error! status: ${response.status}`);
            return response.json();
         })
         .then((data) => {
            if (data.success) {
               if (likeCountSpan) likeCountSpan.textContent = data.likeCount;
               setVote(songName, actionType, vote.toggles + 1);
            } else {
               alert("An error occurred while updating your vote.");
            }
         })
         .catch((error) => {
            console.error("Error:", error);
            alert("A network error occurred. Please try again later.");
         });
   }

   if (likeButton) {
      likeButton.addEventListener("click", function (event) {
         event.preventDefault();
         handleVote(likeUrl, "like", "dislike");
      });
   }

   if (dislikeButton) {
      dislikeButton.addEventListener("click", function (event) {
         event.preventDefault();
         handleVote(dislikeUrl, "dislike", "like");
      });
   }
});
