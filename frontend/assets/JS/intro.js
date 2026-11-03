const introLabel = document.querySelector(".intro-label");
const introTitle = document.querySelector("#intro-title");
const introDescription = document.querySelector(".intro-description");
const introCaption = document.querySelector(".intro-placeholder figcaption");
const introImage = document.querySelector(".intro-image");
const introNext = document.querySelector(".intro-next");

fetch("assets/JSON/Intro.json")
    .then(response => response.json())
    .then(cards => {
        let currentCard = 0;

        function showCard() {
            const card = cards[currentCard];

            introLabel.textContent = card.label;
            introTitle.textContent = card.title;
            introDescription.textContent = card.text;
            introCaption.textContent = card.caption;
            introImage.hidden = !card.image;
            introCaption.hidden = Boolean(card.image);

            if (card.image) {
                introImage.src = card.image;
                introImage.alt = card.alt;
            }
        }

        showCard();
        introNext.hidden = cards.length < 2;
        introNext.addEventListener("click", () => {
            currentCard = (currentCard + 1) % cards.length;
            showCard();
        });
    });
