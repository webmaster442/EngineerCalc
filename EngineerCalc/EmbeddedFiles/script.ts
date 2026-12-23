class Frontend {
    private readonly _outputContainer: HTMLDivElement;
    private readonly _inputField: HTMLTextAreaElement;
    private readonly _submitButton: HTMLButtonElement;
    private readonly _sanitizer: Sanitizer;

    constructor(outputName: string, inputName: string, submitButtonName: string) {
        const foundOutput = document.getElementById(outputName);
        const foundInput = document.getElementById(inputName);
        const foundSubmitButton = document.getElementById(submitButtonName);

        if (!(foundOutput instanceof HTMLDivElement)) {
            throw new Error(`Output container '${outputName}' must be an existing div.`);
        }

        if (!(foundInput instanceof HTMLTextAreaElement)) {
            throw new Error(`Input field '${inputName}' must be an existing textarea.`);
        }

        if (!(foundSubmitButton instanceof HTMLButtonElement)) {
            throw new Error(`Submit button '${submitButtonName}' must be an existing button.`);
        }

        this._submitButton = foundSubmitButton;
        this._outputContainer = foundOutput;
        this._inputField = foundInput;

        const config: SanitizerConfig = {
            attributes: [
                "class", "viewBox", "version",
                "style", "d", "stroke", "fill",
                "fill-opacity", "transform", "fill-rule"
            ],
        };

        this._sanitizer = new Sanitizer(config);
    }

    private async makeRequest(): Promise<void> {
        const sanitized = document.createElement("div");
        if (!("setHTML" in sanitized) || typeof sanitized.setHTML !== "function") {
            throw new Error("This browser does not support safe HTML sanitization.");
        }

        const response = await fetch("/execute", {
            method: "POST",
            headers: { "Content-Type": "text/plain; charset=utf-8" },
            body: this._inputField.value
        });

        if (!response.ok) {
            throw new Error(`Calculation request failed with status ${response.status}.`);
        }

        sanitized.setHTML(await response.text(), { sanitizer: this._sanitizer });

        this._outputContainer.append(...sanitized.childNodes);
        this._inputField.value = "";
        this._inputField.focus();
        //scroll to the bottom of the output container
        this._outputContainer.scrollTop = this._outputContainer.scrollHeight;
    }

    public initialize(): void {
        this._submitButton.addEventListener("click", () => {
            this.makeRequest().catch((error) => {
                alert(`Error during request: ${error}`);
            });
        });
        this._inputField.addEventListener("keydown", (event) => {
            if (event.key === "Enter" && !event.shiftKey && !event.isComposing) {
                event.preventDefault();
                this.makeRequest().catch((error) => {
                    alert(`Error during request: ${error}`);
                });
            }
        });
        this._inputField.focus();
    }
}