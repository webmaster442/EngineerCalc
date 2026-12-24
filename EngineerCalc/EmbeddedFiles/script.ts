class Frontend {
    private readonly _outputContainer: HTMLDivElement;
    private readonly _promptContainer: HTMLDivElement;
    private readonly _inputField: HTMLTextAreaElement;
    private readonly _submitButton: HTMLButtonElement;
    private readonly _sanitizer: Sanitizer;

    constructor(outputName: string, promptName: string, inputName: string, submitButtonName: string) {
        const foundOutput = document.getElementById(outputName);
        const foundPrompt = document.getElementById(promptName);
        const foundInput = document.getElementById(inputName);
        const foundSubmitButton = document.getElementById(submitButtonName);

        if (!(foundOutput instanceof HTMLDivElement)) {
            throw new Error(`Output container '${outputName}' must be an existing div.`);
        }

        if (!(foundPrompt instanceof HTMLDivElement)) {
            throw new Error(`Prompt container '${promptName}' must be an existing div.`);
        }

        if (!(foundInput instanceof HTMLTextAreaElement)) {
            throw new Error(`Input field '${inputName}' must be an existing textarea.`);
        }

        if (!(foundSubmitButton instanceof HTMLButtonElement)) {
            throw new Error(`Submit button '${submitButtonName}' must be an existing button.`);
        }

        this._submitButton = foundSubmitButton;
        this._outputContainer = foundOutput;
        this._promptContainer = foundPrompt;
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

    private async updatePrompt(): Promise<void> {
        const sanitized: HTMLDivElement = document.createElement("div");
        if (!("setHTML" in sanitized) || typeof sanitized.setHTML !== "function") {
            throw new Error("This browser does not support safe HTML sanitization.");
        }
        const response = await fetch("/prompt", {
                method: "GET",
        });

        if (!response.ok) {
            throw new Error(`Prompt request failed with status ${response.status}.`);
        }

        let responseText: string = await response.text();
        sanitized.setHTML(responseText, { sanitizer: this._sanitizer });
        this._promptContainer.innerHTML = sanitized.innerHTML;
    }

    private async makeRequest(): Promise<void> {
        const sanitized: HTMLDivElement = document.createElement("div");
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

        let responseText: string = await response.text();
        sanitized.setHTML(responseText, { sanitizer: this._sanitizer });

        const commands = Array.from(
            sanitized.querySelectorAll("div.cmd[data-cmd]"),
            (element) => element.getAttribute("data-cmd")
        ).filter((command): command is string => command !== null);

        if (commands.indexOf("clear") !== -1) {
            this._outputContainer.innerHTML = "";
        }

        this._outputContainer.append(...sanitized.childNodes);
        this._inputField.value = "";
        this.updatePrompt();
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
        this.updatePrompt();
        this._inputField.focus();
    }
}