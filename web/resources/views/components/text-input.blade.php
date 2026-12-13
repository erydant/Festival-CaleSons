@props(['disabled' => false])

<input @disabled($disabled) {{ $attributes->merge(['class' => 'border-accent-400 dark:border-primary-700 dark:bg-primary-800 dark:text-accent-100 focus:border-accent-500 dark:focus:border-accent-400 focus:ring-accent-500 dark:focus:ring-accent-400 rounded-md shadow-sm']) }}>
