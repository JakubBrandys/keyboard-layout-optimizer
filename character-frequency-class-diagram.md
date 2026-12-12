```mermaid
%%{init: {"flowchart": {"curve": "linear"}}}%%
classDiagram
    direction TB

    class ApplicationController {
        +AnalyzeFile(path) AnalyzedText
        +OptimizeLayout(initialLayout) KeyboardLayout
        +SaveLayout(layout, outputPath) void
        -OnProgressChanged(sender, args) void
    }

    class TextAnalyzer {
        +ProgressChanged: EventHandler~AnalysisProgressEventArgs~
        +Analyze(reader, sourcePath) AnalyzedText
        -CountNGrams(content, length) List~NGramFrequency~
    }

    class AnalyzedText {
        +Id: Guid
        +SourcePath: string
        +Content: string
        +AnalyzedAt: DateTimeOffset
        +TotalCharacters: long
        +Frequencies: IReadOnlyList~NGramFrequency~
        +GetCount(sequence) long
        +GetFrequencies(length) IEnumerable~NGramFrequency~
    }

    class NGramFrequency {
        +Sequence: string
        +Length: int
        +Count: long
    }

    class AnalysisRepository {
        -analyses: List~AnalyzedText~
        +Add(analysis) void
        +GetById(id) AnalyzedText
        +FindByFileName(fragment) IEnumerable~AnalyzedText~
        +FindContaining(sequence) IEnumerable~AnalyzedText~
        +GetTotalCount(sequence) long
        +GetCombinedFrequencies() IReadOnlyList~NGramFrequency~
    }

    class TextFileService {
        +OpenReader(path) StreamReader
        +WriteText(path, content) void
    }

    class AnalysisProgressEventArgs {
        +AnalysisId: Guid
        +SourcePath: string
        +CharactersRead: long
    }

    class KeyboardLayoutOptimizer {
        +SingleKeyWeight: double
        +BigramWeight: double
        +TrigramWeight: double
        +Optimize(frequencies, initialLayout) KeyboardLayout
        +EvaluateCost(frequencies, layout) double
        -GetSingleKeyCost(character, layout) double
        -GetBigramCost(sequence, layout) double
        -GetTrigramCost(sequence, layout) double
    }

    class KeyboardLayout {
        +Name: string
        +Keys: IReadOnlyList~KeyAssignment~
        +GetKey(character) KeyAssignment
        +SwapCharacters(firstKeyId, secondKeyId) void
        +Clone() KeyboardLayout
        +ToText() string
    }

    class KeyAssignment {
        +KeyId: string
        +Character: char
        +Row: double
        +Column: double
        +Hand: string
        +Finger: string
        +PressEffort: double
        +IsFixed: bool
    }
    ApplicationController --> TextAnalyzer
    ApplicationController --> AnalysisRepository
    ApplicationController --> TextFileService
    ApplicationController --> KeyboardLayoutOptimizer
    TextAnalyzer ..> AnalysisProgressEventArgs : every 1000 characters
    AnalysisRepository "1" o-- "0..*" AnalyzedText
    AnalyzedText "1" *-- "0..*" NGramFrequency
    KeyboardLayoutOptimizer ..> KeyboardLayout : optimizes
    KeyboardLayout "1" *-- "1..*" KeyAssignment
```
