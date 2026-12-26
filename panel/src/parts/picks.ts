export interface Choice {
  id: string
  label: string
  isBlocked?: boolean
}

export interface ChoiceGroup {
  title: string
  choices: Choice[]
}
