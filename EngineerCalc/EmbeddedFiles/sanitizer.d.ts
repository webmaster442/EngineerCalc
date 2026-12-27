interface SanitizerConfig {
    attributes?: string[];
}

interface Sanitizer {
    get(): SanitizerConfig;
}

declare var Sanitizer: {
    prototype: Sanitizer;
    new(config?: SanitizerConfig): Sanitizer;
};

interface Element {
    setHTML(input: string, options?: { sanitizer?: Sanitizer | SanitizerConfig }): void;
}
